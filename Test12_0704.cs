using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Mechanical;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using CreatePipe.filter;
using CreatePipe.OfficalSamples;
using CreatePipe.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CreatePipe
{
    [Transaction(TransactionMode.Manual)]
    public class Test12_0704 : IExternalCommand
    {
        private readonly BaseExternalHandler _externalHandler = new BaseExternalHandler();
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;
            Autodesk.Revit.DB.View activeView = uiDoc.ActiveView;
            UIApplication uiApp = commandData.Application;



            ////1222 门窗洞口选择标注
            // 1. 标高选择
            IList<Reference> selectedRefs = uiDoc.Selection.PickObjects(ObjectType.Element, new LevelFilter(), "请选择标高");
            if (selectedRefs == null || selectedRefs.Count < 2) return Result.Cancelled;
            List<Level> levels = new List<Level>();
            foreach (Reference reference in selectedRefs)
            {
                if (reference.ElementId != ElementId.InvalidElementId)
                {
                    if (doc.GetElement(reference) is Level level && !levels.Any(l => l.Id == level.Id))
                    {
                        levels.Add(level);
                    }
                }
            }
            if (levels.Count < 2)
            {
                TaskDialog.Show("提示", "请至少选择两个不同的标高。");
                return Result.Cancelled;
            }
            // 2. 门窗选择
            IList<Reference> openningRefs = uiDoc.Selection.PickObjects(ObjectType.Element, new OpenningFilter(), "请选择门窗");
            if (openningRefs == null || openningRefs.Count == 0) return Result.Cancelled;
            // 3. 确保立/剖面有工作平面以支持 PickPoint
            using (Transaction txPlane = new Transaction(doc, "临时工作平面"))
            {
                txPlane.Start();
                if (activeView.SketchPlane == null)
                {
                    Plane viewPlane = Plane.CreateByNormalAndOrigin(activeView.ViewDirection, activeView.Origin);
                    activeView.SketchPlane = SketchPlane.Create(doc, viewPlane);
                }
                txPlane.Commit();
            }
            XYZ pickPt;
            try
            {
                pickPt = uiDoc.Selection.PickPoint("请点击放置尺寸线的位置");
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                return Result.Cancelled;
            }
            // 4. 准备引用集合与高程去重集合（精度约 0.03mm）
            XYZ upDir = activeView.UpDirection.Normalize();
            ReferenceArray dimRefs = new ReferenceArray();
            HashSet<long> addedElevations = new HashSet<long>();
            foreach (Level lvl in levels)
            {
                long elevKey = (long)Math.Round(new XYZ(0, 0, lvl.Elevation).DotProduct(upDir) * 10000);
                if (addedElevations.Add(elevKey))
                {
                    dimRefs.Append(new Reference(lvl));
                }
            }
            // 5. 提取每个门窗的顶面和底面引用
            Options opt = new Options
            {
                ComputeReferences = true,
                DetailLevel = ViewDetailLevel.Fine
            };
            bool isSection = activeView.ViewType == ViewType.Section;
            XYZ viewOrigin = activeView.Origin;
            XYZ viewDir = activeView.ViewDirection.Normalize();
            foreach (Reference openRef in openningRefs)
            {
                FamilyInstance fi = doc.GetElement(openRef) as FamilyInstance;
                if (fi == null) continue;
                BoundingBoxXYZ bb = fi.get_BoundingBox(null);
                if (bb == null) continue;
                // 5.1 剖面视图中，排除未被剖切面切到的门窗
                if (isSection)
                {
                    // 计算包围盒在视图方向上的投影范围，判断是否跨过剖切面（Origin）
                    double minD = double.MaxValue, maxD = double.MinValue;
                    for (int i = 0; i < 8; i++)
                    {
                        XYZ corner = new XYZ(
                            (i & 1) == 0 ? bb.Min.X : bb.Max.X,
                            (i & 2) == 0 ? bb.Min.Y : bb.Max.Y,
                            (i & 4) == 0 ? bb.Min.Z : bb.Max.Z);
                        double d = (corner - viewOrigin).DotProduct(viewDir);
                        if (d < minD) minD = d;
                        if (d > maxD) maxD = d;
                    }
                    // 包围盒完全在剖切面一侧，说明未剖到
                    if (minD > 1e-4 || maxD < -1e-4) continue;
                }
                // 5.2 优先获取族自带的 Top / Bottom 参照平面
                Reference bottomRef = fi.GetReferences(FamilyInstanceReferenceType.Bottom).FirstOrDefault();
                Reference topRef = fi.GetReferences(FamilyInstanceReferenceType.Top).FirstOrDefault();
                double bottomProj = bb.Min.DotProduct(upDir);
                double topProj = bb.Max.DotProduct(upDir);
                // 5.3 若族未定义 Top/Bottom 参照，则从 3D 几何中提取
                if (bottomRef == null || topRef == null)
                {
                    GeometryElement geomElem = fi.get_Geometry(opt);
                    if (geomElem != null)
                    {
                        double minProj = double.MaxValue;
                        double maxProj = double.MinValue;
                        foreach (GeometryObject geomObj in geomElem)
                        {
                            if (geomObj is GeometryInstance gi)
                            {
                                GeometryElement symbolGeom = gi.GetSymbolGeometry();
                                Transform transform = gi.Transform;
                                foreach (GeometryObject subObj in symbolGeom)
                                {
                                    Solid solid = subObj as Solid;
                                    if (solid == null || solid.Faces.Size == 0) continue;

                                    foreach (Autodesk.Revit.DB.Face face in solid.Faces)
                                    {
                                        PlanarFace planarFace = face as PlanarFace;
                                        if (planarFace == null || planarFace.Reference == null) continue;
                                        XYZ worldNormal = transform.OfVector(planarFace.FaceNormal).Normalize();
                                        if (Math.Abs(Math.Abs(worldNormal.DotProduct(upDir)) - 1.0) > 1e-4) continue;
                                        double proj = transform.OfPoint(planarFace.Origin).DotProduct(upDir);
                                        if (bottomRef == null && proj < minProj)
                                        {
                                            minProj = proj;
                                            bottomProj = proj;
                                            bottomRef = planarFace.Reference;
                                        }
                                        if (topRef == null && proj > maxProj)
                                        {
                                            maxProj = proj;
                                            topProj = proj;
                                            topRef = planarFace.Reference;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                // 5.4 高程去重后再加入标注集合，避免同一高度产生 0 尺寸
                if (bottomRef != null && addedElevations.Add((long)Math.Round(bottomProj * 10000)))
                {
                    dimRefs.Append(bottomRef);
                }
                if (topRef != null && topRef != bottomRef && addedElevations.Add((long)Math.Round(topProj * 10000)))
                {
                    dimRefs.Append(topRef);
                }
            }
            if (dimRefs.Size < 3)
            {
                TaskDialog.Show("提示", "未能提取到有效的门窗顶底面引用。");
                return Result.Failed;
            }
            // 6. 创建一道连续尺寸线
            Line dimLine = Line.CreateUnbound(pickPt, upDir);
            using (Transaction tx = new Transaction(doc, "门窗与标高连续标注"))
            {
                tx.Start();
                ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
                DimensionType dimType = doc.GetElement(defaultDimTypeId) as DimensionType;
                if (dimType != null)
                    doc.Create.NewDimension(activeView, dimLine, dimRefs, dimType);
                else
                    doc.Create.NewDimension(activeView, dimLine, dimRefs);
                tx.Commit();
            }

            ////1222 标高选择标注
            //IList<Reference> selectedRefs = uiDoc.Selection.PickObjects(ObjectType.Element, new LevelFilter(), "请选择标高");
            //if (selectedRefs == null || selectedRefs.Count < 2) return Result.Cancelled;
            //List<Level> levels = new List<Level>();
            //foreach (Reference reference in selectedRefs)
            //{
            //    if (reference.ElementId != ElementId.InvalidElementId)
            //    {
            //        if (doc.GetElement(reference) is Level level && !levels.Any(l => l.Id == level.Id))
            //        {
            //            levels.Add(level);
            //        }
            //    }
            //}
            //if (levels.Count < 2)
            //{
            //    TaskDialog.Show("提示", "请至少选择两个不同的标高。");
            //    return Result.Cancelled;
            //}
            //// 2. 按标高高程从低到高排序
            //levels = levels.OrderBy(l => l.Elevation).ToList();
            //// 3. 确保立/剖面有工作平面以支持 PickPoint
            //XYZ pickPt;
            //using (Transaction txPlane = new Transaction(doc, "临时工作平面"))
            //{
            //    txPlane.Start();
            //    if (activeView.SketchPlane == null)
            //    {
            //        Plane viewPlane = Plane.CreateByNormalAndOrigin(activeView.ViewDirection, activeView.Origin);
            //        activeView.SketchPlane = SketchPlane.Create(doc, viewPlane);
            //    }
            //    txPlane.Commit();
            //}
            //try
            //{
            //    pickPt = uiDoc.Selection.PickPoint("请点击放置分段标高尺寸线的位置");
            //}
            //catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            //{
            //    return Result.Cancelled;
            //}
            //// 4. 构造分段与总高标注线（沿视图 UpDirection 竖直方向）
            //XYZ dimDir = activeView.UpDirection.Normalize();
            //XYZ rightDir = activeView.RightDirection.Normalize();
            //// 分段标注线
            //Line segmentLine = Line.CreateUnbound(pickPt, dimDir);
            //// 总高标注线（向右偏移，避免与分段标注重叠，偏移量随视图比例自适应）
            //double offset = 10.0 * activeView.Scale / 304.8; // 约图纸上 15mm 的距离
            //XYZ totalPt = pickPt.Add(rightDir.Multiply(offset));
            //Line totalLine = Line.CreateUnbound(totalPt, dimDir);
            //// 5. 准备引用集合
            //ReferenceArray segmentRefs = new ReferenceArray();
            //foreach (Level lvl in levels)
            //{
            //    segmentRefs.Append(new Reference(lvl));
            //}
            //ReferenceArray totalRefs = new ReferenceArray();
            //totalRefs.Append(new Reference(levels.First()));
            //totalRefs.Append(new Reference(levels.Last()));
            //// 6. 创建标高标注
            //using (Transaction tx = new Transaction(doc, "标高分段与总高标注"))
            //{
            //    tx.Start();
            //    ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
            //    DimensionType dimType = doc.GetElement(defaultDimTypeId) as DimensionType;
            //    // 生成分段标注
            //    if (dimType != null)
            //        doc.Create.NewDimension(activeView, segmentLine, segmentRefs, dimType);
            //    else
            //        doc.Create.NewDimension(activeView, segmentLine, segmentRefs);
            //    // 标高数量 >= 3 时，额外生成总高标注
            //    if (levels.Count >= 3)
            //    {
            //        if (dimType != null)
            //            doc.Create.NewDimension(activeView, totalLine, totalRefs, dimType);
            //        else
            //            doc.Create.NewDimension(activeView, totalLine, totalRefs);
            //    }
            //    tx.Commit();
            //}

            ////////1220 线性平行标注（墙近面标注）.OK
            //// 1. 选择轴网与墙
            //Reference ref1 = uiDoc.Selection.PickObject(ObjectType.Element, new GridFilter(), "请选择轴网");
            //Grid grid = doc.GetElement(ref1) as Grid;
            //Reference ref2 = uiDoc.Selection.PickObject(ObjectType.Element, new filterWallClass(), "请选择墙");
            //Wall wall = doc.GetElement(ref2) as Wall;
            //if (!(grid?.Curve is Line gridLine) || !(wall?.Location is LocationCurve locCurve) || !(locCurve.Curve is Line wallLine))
            //{
            //    TaskDialog.Show("错误", "请选择直线轴网和直线墙。");
            //    return Result.Failed;
            //}
            //// 2. 投影到当前视图平面（兼容平面、立面、剖面）
            //Line viewGridLine = ProjectLineToView(gridLine, activeView);
            //Line viewWallLine = ProjectLineToView(wallLine, activeView);
            //if (viewGridLine == null || viewWallLine == null)
            //{
            //    TaskDialog.Show("错误", "当前视图方向无法投影所选图元。");
            //    return Result.Failed;
            //}
            //XYZ viewNormal = activeView.ViewDirection.Normalize();
            //XYZ viewOrigin = activeView.Origin;
            //XYZ viewWallDir = viewWallLine.Direction.Normalize();
            //XYZ viewGridDir = viewGridLine.Direction.Normalize();
            //// 3. 确认墙与轴网在当前视图中平行
            //if (Math.Abs(viewWallDir.CrossProduct(viewGridDir).DotProduct(viewNormal)) > 1e-6)
            //{
            //    TaskDialog.Show("错误", "所选墙与轴网在当前视图中不平行。");
            //    return Result.Failed;
            //}
            //// 4. 获取墙的内外侧面引用，并选取在视图内离轴线最近的一侧
            //IList<Reference> sideRefs = HostObjectUtils.GetSideFaces(wall, ShellLayerType.Exterior);
            //IList<Reference> interiorRefs = HostObjectUtils.GetSideFaces(wall, ShellLayerType.Interior);
            //Reference nearestWallFaceRef = null;
            //double nearestDistance = double.MaxValue;
            //foreach (Reference faceRef in sideRefs.Concat(interiorRefs))
            //{
            //    PlanarFace face = wall.GetGeometryObjectFromReference(faceRef) as PlanarFace;
            //    if (face == null) continue;
            //    // 将墙面原点投影到视图平面，再计算到视图内轴线的距离
            //    XYZ faceOriginOnView = face.Origin - viewNormal * (face.Origin - viewOrigin).DotProduct(viewNormal);
            //    IntersectionResult projection = viewGridLine.Project(faceOriginOnView);
            //    if (projection == null) continue;
            //    double distance = faceOriginOnView.DistanceTo(projection.XYZPoint);
            //    if (distance < nearestDistance)
            //    {
            //        nearestDistance = distance;
            //        nearestWallFaceRef = faceRef;
            //    }
            //}
            //if (nearestWallFaceRef == null)
            //{
            //    TaskDialog.Show("错误", "无法取得墙侧面的有效标注引用。");
            //    return Result.Failed;
            //}
            //// 5. 计算垂直于墙/轴网的尺寸线方向
            //XYZ dimDir = viewWallDir.CrossProduct(viewNormal);
            //if (dimDir.IsZeroLength())
            //{
            //    TaskDialog.Show("错误", "当前视图方向无法创建该标注。");
            //    return Result.Failed;
            //}
            //dimDir = dimDir.Normalize();
            //// 6. 将点选墙的位置投影到当前视图平面，使标注直接生成在点选位置附近
            //XYZ pickedPoint = ref2.GlobalPoint;
            //XYZ clickOnView = pickedPoint - viewNormal * (pickedPoint - viewOrigin).DotProduct(viewNormal);
            //Line newLine = Line.CreateUnbound(clickOnView, dimDir);
            //// 7. 创建标注
            //ReferenceArray arrRefs = new ReferenceArray();
            //arrRefs.Append(ref1);                 // 轴网引用
            //arrRefs.Append(nearestWallFaceRef);   // 最近侧墙面引用
            //using (Transaction tx = new Transaction(doc, "轴网与墙侧面距离标注"))
            //{
            //    tx.Start();
            //    ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
            //    DimensionType dimType = doc.GetElement(defaultDimTypeId) as DimensionType;
            //    if (dimType != null)
            //        doc.Create.NewDimension(activeView, newLine, arrRefs, dimType);
            //    else
            //        doc.Create.NewDimension(activeView, newLine, arrRefs);
            //    tx.Commit();
            //}
            //////例程结束

            //1222 管道中心标注 与 墙完全相同
            ////////1220 线性平行标注（墙中线标注）.OK
            /////// 1. 选择轴网与墙
            //Reference ref1 = uiDoc.Selection.PickObject(ObjectType.Element, new GridFilter(), "请选择轴网");
            //Reference ref2 = uiDoc.Selection.PickObject(ObjectType.Element, new filterWallClass(), "请选择墙实例");
            //Element wallElem = doc.GetElement(ref2);
            //LocationCurve locCurve = wallElem?.Location as LocationCurve;
            //Line rawWallLine = locCurve?.Curve as Line;
            //if (rawWallLine == null)
            //{
            //    TaskDialog.Show("错误", "所选墙体不是直线墙，无法标注。");
            //    return Result.Failed;
            //}
            //// 2. 将墙线投影到当前视图平面（兼容平面、立面、剖面）
            //Line viewWallLine = ProjectLineToView(rawWallLine, activeView);
            //if (viewWallLine == null)
            //{
            //    TaskDialog.Show("错误", "当前视图方向无法投影该墙体。");
            //    return Result.Failed;
            //}
            //ReferenceArray arrRefs = new ReferenceArray();
            //arrRefs.Append(ref1);
            //arrRefs.Append(ref2);
            //// 3. 基于投影后的墙线构造标注线
            //XYZ wallDir = viewWallLine.Direction.Normalize();
            //XYZ dimDir = wallDir.CrossProduct(activeView.ViewDirection.Normalize());
            //if (dimDir.IsZeroLength())
            //{
            //    TaskDialog.Show("错误", "当前视图方向无法创建该标注。");
            //    return Result.Failed;
            //}
            //dimDir = dimDir.Normalize();
            //// 获取点击墙体时的三维点，并投影到当前视图平面
            //XYZ clickPoint = ref2.GlobalPoint;
            //XYZ viewNormal = activeView.ViewDirection.Normalize();
            //XYZ viewOrigin = activeView.Origin;
            //XYZ clickOnView = clickPoint - viewNormal * (clickPoint - viewOrigin).DotProduct(viewNormal);
            //// 直接以投影后的点击位置作为尺寸线基点（无需再计算 mid）
            //Line newLine = Line.CreateUnbound(clickOnView, dimDir);
            //// 4. 创建标注
            //using (Transaction tx = new Transaction(doc, "轴网与墙平行标注"))
            //{
            //    tx.Start();
            //    ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
            //    DimensionType defaultDimType = doc.GetElement(defaultDimTypeId) as DimensionType;
            //    if (defaultDimType != null)
            //        doc.Create.NewDimension(activeView, newLine, arrRefs, defaultDimType);
            //    else
            //        doc.Create.NewDimension(activeView, newLine, arrRefs);
            //    tx.Commit();
            //}  
            ////例程结束


            return Result.Succeeded;
        }
        /// <summary>
        /// 将三维直线投影到指定视图平面；若直线垂直于视线（如立剖面中的竖向投影），则使用视图 Up 方向。
        /// </summary>
        private Line ProjectLineToView(Line rawLine, View view)
        {
            if (rawLine == null || view == null) return null;
            XYZ viewNormal = view.ViewDirection.Normalize();
            XYZ viewOrigin = view.Origin;
            XYZ a = rawLine.GetEndPoint(0);
            XYZ b = rawLine.GetEndPoint(1);
            // 投影到视图平面
            XYZ a2 = a - viewNormal * (a - viewOrigin).DotProduct(viewNormal);
            XYZ b2 = b - viewNormal * (b - viewOrigin).DotProduct(viewNormal);
            XYZ delta = b2 - a2;
            if (delta.GetLength() > 1e-6)
            {
                // 平面视图，或立剖面中投影为线的图元
                return Line.CreateBound(a2, b2);
            }
            else
            {
                // 立剖面中垂直于视线、在视图中显示为竖向的图元
                XYZ viewUp = view.UpDirection.Normalize();
                XYZ upOnView = viewUp - viewNormal * viewUp.DotProduct(viewNormal);
                if (upOnView.GetLength() < 1e-6) return null;
                upOnView = upOnView.Normalize();
                return Line.CreateBound(a2 - upOnView * 1.0, a2 + upOnView * 1.0);
            }
        }
        private double DotProduct2D(XYZ p, XYZ v) => p.X * v.X + p.Y * v.Y;
        bool PointOnTheLeft(XYZ point, XYZ point1, XYZ point2)
        {
            double r = (point1.X - point2.X) / (point1.Y - point2.Y) * (point.Y - point2.Y) + point2.X;
            if (r > point.X)
            {
                return true;
            }
            return false;
        }


        //初生成矩形柱方法
        /// <summary>
        /// 根据给定的尺寸，查找或创建一个新的柱族类型
        /// </summary>
        /// <param name="doc">Revit文档</param>
        /// <param name="targetFamilyName">目标族名称，如 "CADC_柱-混凝土-矩形"</param>
        /// <param name="b">柱的宽度（英制单位）</param>
        /// <param name="h">柱的高度（英制单位）</param>
        /// <param name="transaction">当前活动的事务</param>
        /// <returns>匹配或新建的FamilySymbol，失败则返回null</returns>
        private FamilySymbol CreateOrGetColumnSymbol(Document doc, string targetFamilyName, double b, double h, Transaction transaction)
        {
            // 使用LINQ更高效地查找目标族的所有类型
            FamilySymbol baseSymbol = new FilteredElementCollector(doc)
                .OfClass(typeof(FamilySymbol)).OfType<FamilySymbol>()
                .FirstOrDefault(fs => fs.Family.Name == targetFamilyName);
            if (baseSymbol == null)
            {
                TaskDialog.Show("错误", $"未在项目中找到名为 '{targetFamilyName}' 的族。");
                return null;
            }
            // 定义一个比较容差，避免浮点数精度问题
            double tolerance = 0.001;
            // 查找具有相同尺寸的现有类型
            // 这是更稳健的方法：直接比较参数值，而不是比较类型名称字符串
            Family family = baseSymbol.Family;
            foreach (ElementId symbolId in family.GetFamilySymbolIds())
            {
                FamilySymbol symbol = doc.GetElement(symbolId) as FamilySymbol;
                if (symbol == null) continue;
                Parameter paramB = symbol.LookupParameter("b");
                Parameter paramH = symbol.LookupParameter("h");
                if (paramB != null && paramH != null &&
                    Math.Abs(paramB.AsDouble() - b) < tolerance &&
                    Math.Abs(paramH.AsDouble() - h) < tolerance)
                {
                    return symbol; // 找到完全匹配的类型
                }
            }
            // 如果没有找到，则创建新类型
            try
            {
                // 确保基础类型已激活
                if (!baseSymbol.IsActive) baseSymbol.Activate();
                // 将尺寸转换为毫米并四舍五入，用于命名
                string typeName = $"{Math.Round(b * 304.8)} x {Math.Round(h * 304.8)}mm";
                FamilySymbol newSymbol = baseSymbol.Duplicate(typeName) as FamilySymbol;
                // 设置新类型的尺寸参数，注意：修改操作必须在事务中
                Parameter widthParam = newSymbol.LookupParameter("b");
                Parameter heightParam = newSymbol.LookupParameter("h");
                if (widthParam != null && heightParam != null)
                {
                    widthParam.Set(b);
                    heightParam.Set(h);
                    return newSymbol;
                }
                else
                {
                    TaskDialog.Show("错误", $"族 '{targetFamilyName}' 中找不到参数 'b' 或 'h'。");
                    // 刚创建的类型是无效的，需要回滚事务
                    transaction.RollBack();
                    return null;
                }
            }
            catch (Exception ex)
            {
                TaskDialog.Show("创建族类型失败", $"为尺寸 {b * 304.8:F2}x{h * 304.8:F2} 创建新类型时出错: {ex.Message}");
                transaction.RollBack();
                return null;
            }
        }
        /// <summary>
        /// 根据给定的尺寸，查找或创建一个新的【矩形】柱族类型
        /// </summary>
        private FamilySymbol CreateOrGetRectangularColumnSymbol(Document doc, string targetFamilyName, double b, double h, Transaction transaction)
        {
            FamilySymbol baseSymbol = new FilteredElementCollector(doc)
                .OfClass(typeof(FamilySymbol)).OfType<FamilySymbol>()
                .FirstOrDefault(fs => fs.Family.Name == targetFamilyName);
            if (baseSymbol == null)
            {
                TaskDialog.Show("错误", $"未在项目中找到名为 '{targetFamilyName}' 的族。");
                return null;
            }
            double tolerance = 0.001; // 容差
            Family family = baseSymbol.Family;
            foreach (ElementId symbolId in family.GetFamilySymbolIds())
            {
                FamilySymbol symbol = doc.GetElement(symbolId) as FamilySymbol;
                if (symbol == null) continue;
                Parameter paramB = symbol.LookupParameter("b");
                Parameter paramH = symbol.LookupParameter("h");
                // 同时检查 b x h 和 h x b 两种情况，更鲁棒
                if (paramB != null && paramH != null &&
                    ((Math.Abs(paramB.AsDouble() - b) < tolerance && Math.Abs(paramH.AsDouble() - h) < tolerance) ||
                     (Math.Abs(paramB.AsDouble() - h) < tolerance && Math.Abs(paramH.AsDouble() - b) < tolerance)))
                {
                    return symbol;
                }
            }
            try
            {
                if (!baseSymbol.IsActive) baseSymbol.Activate();
                string typeName = $"{Math.Round(b * 304.8)} x {Math.Round(h * 304.8)}";
                FamilySymbol newSymbol = baseSymbol.Duplicate(typeName) as FamilySymbol;
                Parameter widthParam = newSymbol.LookupParameter("b");
                Parameter heightParam = newSymbol.LookupParameter("h");
                if (widthParam != null && heightParam != null)
                {
                    widthParam.Set(b);
                    heightParam.Set(h);
                    return newSymbol;
                }
                else
                {
                    TaskDialog.Show("错误", $"族 '{targetFamilyName}' 中找不到参数 'b' 或 'h'。");
                    transaction.RollBack();
                    return null;
                }
            }
            catch (Exception ex)
            {
                TaskDialog.Show("创建族类型失败", $"为尺寸 {b * 304.8:F2}x{h * 304.8:F2} 创建新类型时出错: {ex.Message}");
                transaction.RollBack();
                return null;
            }
        }
        /// <summary>
        /// 根据给定的直径，查找或创建一个新的【圆形】柱族类型
        /// </summary>
        private FamilySymbol CreateOrGetRoundColumnSymbol(Document doc, string targetFamilyName, double diameter, Transaction transaction)
        {
            FamilySymbol baseSymbol = new FilteredElementCollector(doc)
                .OfClass(typeof(FamilySymbol)).OfType<FamilySymbol>()
                .FirstOrDefault(fs => fs.Family.Name == targetFamilyName);
            if (baseSymbol == null)
            {
                TaskDialog.Show("错误", $"未在项目中找到名为 '{targetFamilyName}' 的族。");
                return null;
            }
            double tolerance = 0.001;
            Family family = baseSymbol.Family;
            foreach (ElementId symbolId in family.GetFamilySymbolIds())
            {
                FamilySymbol symbol = doc.GetElement(symbolId) as FamilySymbol;
                if (symbol == null) continue;
                // 圆柱直径参数通常也叫 'b' 或 'd'，这里假设是 'b'
                Parameter paramB = symbol.LookupParameter("b");
                if (paramB != null && Math.Abs(paramB.AsDouble() - diameter) < tolerance)
                {
                    return symbol; // 找到匹配的类型
                }
            }
            try
            {
                if (!baseSymbol.IsActive) baseSymbol.Activate();
                string typeName = $"D{Math.Round(diameter * 304.8)}"; // 命名为 D+直径(mm)
                FamilySymbol newSymbol = baseSymbol.Duplicate(typeName) as FamilySymbol;
                Parameter diameterParam = newSymbol.LookupParameter("b");
                if (diameterParam != null)
                {
                    diameterParam.Set(diameter);
                    return newSymbol;
                }
                else
                {
                    TaskDialog.Show("错误", $"族 '{targetFamilyName}' 中找不到直径参数 'b'。");
                    transaction.RollBack();
                    return null;
                }
            }
            catch (Exception ex)
            {
                TaskDialog.Show("创建族类型失败", $"为直径 {diameter * 304.8:F2} 创建新类型时出错: {ex.Message}");
                transaction.RollBack();
                return null;
            }
        }
        /// <summary>
        /// 在指定点创建柱子实例
        /// </summary>
        private void CreateColumnInstance(Document doc, XYZ centerPoint, FamilySymbol symbol)
        {
            if (!symbol.IsActive) symbol.Activate();
            // 创建实例，默认标高为当前视图标高，偏移为0
            doc.Create.NewFamilyInstance(centerPoint, symbol, doc.ActiveView.GenLevel, StructuralType.Column);
        }

        //1129 房间画三角辅助方法
        // Revit 内部长度单位为英尺。短于此值的轮廓边会导致预检失败。
        private const double MinEdgeFeet = 0.01;
        // 圆弧离散后的边长阈值。应大于或等于 MinEdgeFeet。
        private const double ArcChordFeet = 0.05;
        private const double Eps = 1e-9;
        private static bool TryGetRoomPolygon(Room room, out List<XYZ> polygon, out string error)
        {
            polygon = new List<XYZ>();
            error = null;

            SpatialElementBoundaryOptions options =
                new SpatialElementBoundaryOptions
                {
                    SpatialElementBoundaryLocation =
                        SpatialElementBoundaryLocation.Finish
                };

            IList<IList<BoundarySegment>> loops =
                room.GetBoundarySegments(options);

            if (loops == null || loops.Count == 0)
            {
                error = "未能读取房间边界。";
                return false;
            }

            // 本实现不处理洞或多个边界环。
            if (loops.Count != 1)
            {
                error = "房间包含多个边界环或洞。本实现不处理此类房间。";
                return false;
            }

            IList<BoundarySegment> segments = loops[0];
            if (segments == null || segments.Count == 0)
            {
                error = "房间边界为空。";
                return false;
            }

            foreach (BoundarySegment segment in segments)
            {
                Curve curve = segment.GetCurve();
                IList<XYZ> points = curve.Tessellate();

                if (points == null || points.Count < 2)
                {
                    error = "边界曲线离散失败。";
                    return false;
                }

                // 每条边只追加起点。下一条边会追加它自己的起点。
                XYZ start = points[0];
                if (polygon.Count == 0 ||
                    polygon[polygon.Count - 1].DistanceTo(start) > Eps)
                {
                    polygon.Add(start);
                }

                // 曲线内部离散点用于弧线近似；不重复添加曲线终点。
                for (int i = 1; i < points.Count - 1; i++)
                {
                    if (polygon[polygon.Count - 1].DistanceTo(points[i]) > Eps)
                        polygon.Add(points[i]);
                }
            }

            RemoveClosingDuplicate(polygon);

            if (polygon.Count < 3)
            {
                error = "轮廓有效顶点少于 3 个。";
                return false;
            }

            // 房间边界应基本位于水平平面。算法仅使用 XY 坐标。
            double z = polygon[0].Z;
            if (polygon.Any(p => Math.Abs(p.Z - z) > 1e-5))
            {
                error = "房间边界不是水平轮廓，本实现只处理水平平面房间。";
                return false;
            }

            for (int i = 0; i < polygon.Count; i++)
            {
                XYZ a = polygon[i];
                XYZ b = polygon[(i + 1) % polygon.Count];

                if (a.DistanceTo(b) < MinEdgeFeet)
                {
                    error =
                        "轮廓存在过短边，已在预检阶段排除。\n" +
                        "边长阈值：" + MinEdgeFeet.ToString("F4") + " ft\n" +
                        "短边长度：" + a.DistanceTo(b).ToString("F4") + " ft\n\n" +
                        "请调整 MinEdgeFeet，或修正房间边界后重试。";
                    return false;
                }

                //// 防止弧线离散过稀导致边长过大。
                //if (a.DistanceTo(b) > ArcChordFeet * 1.5)
                //{
                //    error =
                //        "离散后出现过长轮廓边。请减小 ArcChordFeet，" +
                //        "提高弧线离散精度后重试。";
                //    return false;
                //}
            }

            if (SignedArea(polygon) < 0)
                polygon.Reverse();

            return true;
        }
        private static void RemoveClosingDuplicate(List<XYZ> points)
        {
            if (points.Count > 1 &&
                points[0].DistanceTo(points[points.Count - 1]) <= Eps)
            {
                points.RemoveAt(points.Count - 1);
            }
        }
        private static bool TryTriangulate(List<XYZ> polygon, out List<Triangle> triangles, out string error)
        {
            triangles = new List<Triangle>();
            error = null;

            var remaining = Enumerable.Range(0, polygon.Count).ToList();
            int safety = polygon.Count * polygon.Count;

            while (remaining.Count > 3 && safety-- > 0)
            {
                bool earFound = false;

                for (int i = 0; i < remaining.Count; i++)
                {
                    int prev = remaining[(i - 1 + remaining.Count) % remaining.Count];
                    int curr = remaining[i];
                    int next = remaining[(i + 1) % remaining.Count];

                    if (Cross(polygon[prev], polygon[curr], polygon[next]) <= Eps)
                        continue;

                    bool containsVertex = false;

                    foreach (int test in remaining)
                    {
                        if (test == prev || test == curr || test == next)
                            continue;

                        if (PointInTriangle(
                            polygon[test],
                            polygon[prev],
                            polygon[curr],
                            polygon[next]))
                        {
                            containsVertex = true;
                            break;
                        }
                    }

                    if (containsVertex)
                        continue;

                    triangles.Add(new Triangle(prev, curr, next));
                    remaining.RemoveAt(i);
                    earFound = true;
                    break;
                }

                if (!earFound)
                {
                    error =
                        "耳切法找不到有效耳顶点。请检查轮廓是否为简单多边形，" +
                        "或调整弧线离散精度。";
                    return false;
                }
            }

            if (remaining.Count != 3)
            {
                error = "三角剖分未能收敛。";
                return false;
            }

            triangles.Add(new Triangle(
                remaining[0],
                remaining[1],
                remaining[2]));

            return triangles.Count == polygon.Count - 2;
        }
        private static bool TryThreeColor(List<Triangle> triangles, int vertexCount, out List<int> guardVertices, out string error)
        {
            guardVertices = new List<int>();
            error = null;

            var graph = new HashSet<int>[vertexCount];
            for (int i = 0; i < vertexCount; i++)
                graph[i] = new HashSet<int>();

            foreach (Triangle t in triangles)
            {
                AddEdge(graph, t.A, t.B);
                AddEdge(graph, t.B, t.C);
                AddEdge(graph, t.C, t.A);
            }

            int[] colors = Enumerable.Repeat(-1, vertexCount).ToArray();

            // 三色染色用回溯求解。房间轮廓顶点通常不多；
            // 选择“已着色邻居最多”的顶点减少搜索量。
            if (!ColorGraph(graph, colors))
            {
                error = "无法为三角剖分邻接图进行三色染色。";
                return false;
            }

            int[] counts = new int[3];
            for (int i = 0; i < colors.Length; i++)
                counts[colors[i]]++;

            int guardColor = Enumerable.Range(0, 3)
                .OrderBy(c => counts[c])
                .First();

            for (int i = 0; i < colors.Length; i++)
            {
                if (colors[i] == guardColor)
                    guardVertices.Add(i);
            }

            return true;
        }
        private static bool ColorGraph(HashSet<int>[] graph, int[] colors)
        {
            int vertex = -1;
            int bestDegree = -1;

            for (int i = 0; i < colors.Length; i++)
            {
                if (colors[i] != -1)
                    continue;

                int coloredNeighbors = graph[i].Count(n => colors[n] != -1);
                if (coloredNeighbors > bestDegree)
                {
                    bestDegree = coloredNeighbors;
                    vertex = i;
                }
            }

            if (vertex == -1)
                return true;

            bool[] unavailable = new bool[3];
            foreach (int neighbor in graph[vertex])
            {
                if (colors[neighbor] >= 0)
                    unavailable[colors[neighbor]] = true;
            }

            for (int color = 0; color < 3; color++)
            {
                if (unavailable[color])
                    continue;

                colors[vertex] = color;

                if (ColorGraph(graph, colors))
                    return true;

                colors[vertex] = -1;
            }

            return false;
        }
        private static void AddEdge(HashSet<int>[] graph, int a, int b)
        {
            graph[a].Add(b);
            graph[b].Add(a);
        }
        private static bool PointInTriangle(XYZ p, XYZ a, XYZ b, XYZ c)
        {
            double c1 = Cross(a, b, p);
            double c2 = Cross(b, c, p);
            double c3 = Cross(c, a, p);

            return c1 >= -Eps && c2 >= -Eps && c3 >= -Eps;
        }
        private static double Cross(XYZ a, XYZ b, XYZ c)
        {
            return (b.X - a.X) * (c.Y - a.Y)
                 - (b.Y - a.Y) * (c.X - a.X);
        }
        private static double SignedArea(List<XYZ> polygon)
        {
            double area = 0;

            for (int i = 0; i < polygon.Count; i++)
            {
                XYZ a = polygon[i];
                XYZ b = polygon[(i + 1) % polygon.Count];
                area += a.X * b.Y - b.X * a.Y;
            }

            return area * 0.5;
        }
        private static void AddDetailLine(Document doc, View view, SketchPlane sketchPlane, XYZ a, XYZ b)
        {
            if (a.DistanceTo(b) <= Eps)
                return;

            Line line = Line.CreateBound(a, b);
            doc.Create.NewDetailCurve(view, line);
        }
        private static void AddGuardMarker(Document doc, View view, SketchPlane sketchPlane, XYZ point)
        {
            // 用两条短详图线绘制 X 形守卫标记。
            double halfSize = 0.3;
            XYZ a = new XYZ(point.X - halfSize, point.Y - halfSize, point.Z);
            XYZ b = new XYZ(point.X + halfSize, point.Y + halfSize, point.Z);
            XYZ c = new XYZ(point.X - halfSize, point.Y + halfSize, point.Z);
            XYZ d = new XYZ(point.X + halfSize, point.Y - halfSize, point.Z);

            doc.Create.NewDetailCurve(view, Line.CreateBound(a, b));
            doc.Create.NewDetailCurve(view, Line.CreateBound(c, d));
        }
        private class Triangle
        {
            public int A { get; private set; }
            public int B { get; private set; }
            public int C { get; private set; }

            public Triangle(int a, int b, int c)
            {
                A = a;
                B = b;
                C = c;
            }
        }

        //1128 HY4给修改代码Join 后校验方向
        // 返回 0=已正确，1=连接/切换异常，2=切换后仍不正确
        private int EnsureJoinOrder(Document doc, Element cutter, Element cuttee)
        {
            try
            {
                if (!JoinGeometryUtils.AreElementsJoined(doc, cutter, cuttee))
                    JoinGeometryUtils.JoinGeometry(doc, cutter, cuttee);
                // 关键：无论刚 Join 还是原本已连接，都校验方向
                if (!JoinGeometryUtils.IsCuttingElementInJoin(doc, cutter, cuttee))
                    JoinGeometryUtils.SwitchJoinOrder(doc, cutter, cuttee);
                return JoinGeometryUtils.IsCuttingElementInJoin(doc, cutter, cuttee) ? 0 : 2;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"元素 {cutter.Id}/{cuttee.Id} 失败: {ex.Message}");
                return 1;
            }
        }
        //1128 HY4给修改代码
        private List<Element> GetIntersectingElements(Document doc, Element element, double expandFt, IList<Element> candidates, params BuiltInCategory[] wanted)
        {
            BoundingBoxXYZ bbox = element.get_BoundingBox(null);
            var result = new List<Element>();
            if (bbox == null) return result;

            XYZ d = new XYZ(expandFt, expandFt, expandFt);
            Outline outline = new Outline(bbox.Min - d, bbox.Max + d);
            var want = new HashSet<BuiltInCategory>(wanted);

            foreach (Element e in candidates)
            {
                if (e.Id == element.Id || e.Category == null) continue;
                //if (!want.Contains(e.Category.BuiltInCategory)) continue;
                BoundingBoxXYZ bb = e.get_BoundingBox(null);
                if (bb == null) continue;
                if (bb.Max.X < outline.MinimumPoint.X || bb.Min.X > outline.MaximumPoint.X ||
                    bb.Max.Y < outline.MinimumPoint.Y || bb.Min.Y > outline.MaximumPoint.Y ||
                    bb.Max.Z < outline.MinimumPoint.Z || bb.Min.Z > outline.MaximumPoint.Z) continue;
                result.Add(e);
            }
            return result;
        }
        /////// <summary>
        /////// 确保两个元素被连接，并且第一个元素切割第二个元素。
        /////// </summary>
        //private void EnsureJoinOrder(Document doc, Element cutter, Element cuttee)
        //{
        //    if (!JoinGeometryUtils.AreElementsJoined(doc, cutter, cuttee))
        //    {
        //        try
        //        {
        //            JoinGeometryUtils.JoinGeometry(doc, cutter, cuttee);
        //        }
        //        catch (Exception ex)
        //        {
        //            // 记录连接失败的日志，对于调试很重要
        //            System.Diagnostics.Debug.WriteLine($"无法连接元素 {cutter.Id} 和 {cuttee.Id}: {ex.Message}");
        //        }
        //    }
        //    else
        //    {
        //        // 如果已经连接，检查顺序是否正确
        //        if (!JoinGeometryUtils.IsCuttingElementInJoin(doc, cutter, cuttee))
        //        {
        //            try
        //            {
        //                JoinGeometryUtils.SwitchJoinOrder(doc, cutter, cuttee);
        //            }
        //            catch (Exception ex)
        //            {
        //                System.Diagnostics.Debug.WriteLine($"无法切换元素 {cutter.Id} 和 {cuttee.Id} 的连接顺序: {ex.Message}");
        //            }
        //        }
        //    }
        //}
        /////// <summary>
        /////// 获取与给定元素包围盒相交的元素（梁和楼板）。
        /////// </summary>
        //private List<Element> GetIntersectingElements(Document doc, Element element, double expansionAmount)
        //{
        //    // 使用 get_BoundingBox(null) 获取模型空间的完整3D包围盒
        //    BoundingBoxXYZ bbox = element.get_BoundingBox(null);
        //    if (bbox == null) return new List<Element>();
        //    // 扩大包围盒以确保捕捉到所有接触的元素
        //    Outline outline = new Outline(bbox.Min - new XYZ(expansionAmount, expansionAmount, expansionAmount),
        //                                  bbox.Max + new XYZ(expansionAmount, expansionAmount, expansionAmount));
        //    // 使用 BoundingBoxIntersectsFilter 时，公差应非常小
        //    BoundingBoxIntersectsFilter bbFilter = new BoundingBoxIntersectsFilter(outline, 1e-9);
        //    // 定义要查找的元素类别
        //    var categoryFilters = new List<ElementFilter>
        //    {
        //        new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming),
        //        new ElementCategoryFilter(BuiltInCategory.OST_Floors)
        //    };
        //    var logicalOrFilter = new LogicalOrFilter(categoryFilters);
        //    var finalFilter = new LogicalAndFilter(bbFilter, logicalOrFilter);
        //    return new FilteredElementCollector(doc).WherePasses(finalFilter)
        //        .Where(e => e.Id != element.Id).ToList();
        //}
        //// 1125 楼层切柱/机电/墙 放弃
        ////private int _maximum;
        //public int Maximum { get => _maximum; set => SetProperty(ref _maximum, value); }
        //Action<string> onSelected = selectedName => { TaskDialog.Show("tt", selectedName); }; 是一个没有闭包的回调。如果在这个 Lambda 中引用了外部变量（如 doc、selectedIds、计数器等），就产生了带闭包的回调。
        //0323 进度条调用模板，无需单独声明ProgressBar
        //    TransactionWithProgressBarHelper.Execute(doc, "提取构件信息", (service) =>
        //    {
        //        service.UpdateMax(sortedIds.Count());
        //        int index = 0;
        //        foreach (var id in sortedIds)
        //        {
        //            service.Update(++index, id.Value.ToString());
        //        }
        //    });
        ////例程结束
        public static ElementId RaycastNearest(Document doc, XYZ origin, XYZ direction, double deltaHeight, Autodesk.Revit.DB.View view = null)
        {
            // 规范化方向向量
            direction = direction.Normalize();
            // 创建ReferenceIntersector
            ReferenceIntersector intersector;
            if (view != null)
            {
                intersector = new ReferenceIntersector((View3D)view);
            }
            else
            {
                // 使用3D视图设置进行检测
                intersector = new ReferenceIntersector(Find3DView(doc) ?? throw new System.Exception("找不到可用的3D视图"));
            }
            // 设置查找最近的交点
            intersector.TargetType = FindReferenceTarget.Face;
            intersector.FindReferencesInRevitLinks = true;
            XYZ originptWithHeight = new XYZ(origin.X, origin.Y, deltaHeight / 304.8);
            // 执行射线检测
            ReferenceWithContext referenceWithContext = intersector.FindNearest(originptWithHeight, direction);
            //ReferenceWithContext referenceWithContext = intersector.FindNearest(origin, direction);
            if (referenceWithContext == null) return ElementId.InvalidElementId;
            // 获取碰撞图元的ElementId
            Reference reference = referenceWithContext.GetReference();
            return reference?.ElementId ?? ElementId.InvalidElementId;
        }
        private static View3D Find3DView(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfClass(typeof(View3D));
            foreach (View3D view in collector)
            {
                if (!view.IsTemplate && view.Name != "{3D}") return view;
            }
            return null;
        }
        /// <summary>
        /// 查找最适合进行射线检测的3D视图
        /// </summary>
        private View3D FindBest3DView(Document doc)
        {
            var collector = new FilteredElementCollector(doc).OfClass(typeof(View3D));
            View3D default3DView = collector.Cast<View3D>().FirstOrDefault(v => !v.IsTemplate && v.Name == "{3D}");
            return default3DView ?? collector.Cast<View3D>().FirstOrDefault(v => !v.IsTemplate);
        }
    }
    public class QueryResult
    {
        public ElementId ElementId { get; set; }
        public string CategoryName { get; set; }
        public double DistToGrid1_mm { get; set; }
        public double DistToGrid2_mm { get; set; }
        public string CloserGridName { get; set; }
    }
}
