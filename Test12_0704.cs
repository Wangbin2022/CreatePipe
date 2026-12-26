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
using System.Security.Cryptography;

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

            //1226 空立面标记和位置重叠的重复立面标记，测试有问题，考察以后是否还有必要深化。
            using (Transaction trans = new Transaction(doc, "检查并修复四向立面"))
            {
                trans.Start();
                string resultMsg = CheckAndFixElevations(doc);
                trans.Commit();
                TaskDialog.Show("立面检查结果", resultMsg);
            }

            ////1226 门窗洞口按边界标注，待测试
            //if (!(activeView is ViewPlan))
            //{
            //    TaskDialog.Show("提示", "请在平面视图中执行。");
            //    return Result.Cancelled;
            //}
            //Reference r1, r2;
            //try
            //{
            //    r1 = uiDoc.Selection.PickObject(ObjectType.Element, new FamilyInstanceFilterClass(), "选择族实例");
            //    r2 = uiDoc.Selection.PickObject(ObjectType.Element, new GridFilter(), "选择轴网");
            //}
            //catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            //{
            //    return Result.Cancelled;
            //}
            //FamilyInstance fi = doc.GetElement(r1.ElementId) as FamilyInstance;
            //Grid tmpGrid = doc.GetElement(r2.ElementId) as Grid;

            //// 1. 获取轴网曲线（只考虑直线轴网），强制投影到 Z = 0 平面
            //Curve gridCurve = tmpGrid.Curve;
            //if (!(gridCurve is Line))
            //{
            //    TaskDialog.Show("提示", "当前仅支持直线轴网的标注。");
            //    return Result.Cancelled;
            //}

            //XYZ p0 = new XYZ(gridCurve.GetEndPoint(0).X, gridCurve.GetEndPoint(0).Y, 0);
            //XYZ p1 = new XYZ(gridCurve.GetEndPoint(1).X, gridCurve.GetEndPoint(1).Y, 0);
            //Line flatGridLine = Line.CreateUnbound(p0, p1.Subtract(p0).Normalize());
            //XYZ gridDir = flatGridLine.Direction.Normalize();

            //// 2. 判断是否为门或窗
            //bool isDoorOrWindow = fi.Category != null &&
            //    (fi.Category.Id.IntegerValue == (int)BuiltInCategory.OST_Doors ||
            //     fi.Category.Id.IntegerValue == (int)BuiltInCategory.OST_Windows);

            //XYZ selPoint = null;
            //Reference fiRef = null;

            //if (isDoorOrWindow)
            //{
            //    // --- 门窗分支：提取最靠近轴线且与轴线平行的几何面 ---
            //    Options opt = new Options
            //    {
            //        ComputeReferences = true,
            //        View = activeView,
            //        IncludeNonVisibleObjects = false
            //    };

            //    GeometryElement geomElem = fi.get_Geometry(opt);
            //    double minDist = double.MaxValue;

            //    foreach (GeometryObject geomObj in geomElem)
            //    {
            //        IEnumerable<Solid> solids = null;
            //        if (geomObj is Solid s && s.Volume > 0)
            //        {
            //            solids = new[] { s };
            //        }
            //        else if (geomObj is GeometryInstance geomInst)
            //        {
            //            // 必须使用 GetInstanceGeometry() 以获取项目坐标系下的面及有效 Reference
            //            solids = geomInst.GetInstanceGeometry().OfType<Solid>().Where(x => x.Volume > 0);
            //        }

            //        if (solids == null) continue;

            //        foreach (Solid solid in solids)
            //        {
            //            foreach (Autodesk.Revit.DB.Face face in solid.Faces)
            //            {
            //                if (!(face is PlanarFace planarFace) || planarFace.Reference == null)
            //                    continue;

            //                // 忽略水平面（顶面/底面）
            //                XYZ normal2D = new XYZ(planarFace.FaceNormal.X, planarFace.FaceNormal.Y, 0);
            //                if (normal2D.GetLength() < 0.001) continue;
            //                normal2D = normal2D.Normalize();

            //                // 面法线必须垂直于轴线方向（即该面与轴线平行）
            //                if (Math.Abs(normal2D.DotProduct(gridDir)) < 0.001)
            //                {
            //                    XYZ faceOrigin2D = new XYZ(planarFace.Origin.X, planarFace.Origin.Y, 0);
            //                    double dist = flatGridLine.Distance(faceOrigin2D);

            //                    if (dist < minDist)
            //                    {
            //                        minDist = dist;
            //                        fiRef = planarFace.Reference;
            //                        selPoint = faceOrigin2D;
            //                    }
            //                }
            //            }
            //        }
            //    }

            //    if (fiRef == null || selPoint == null)
            //    {
            //        TaskDialog.Show("提示", "未在门窗上找到与所选轴网平行的洞口侧边面。");
            //        return Result.Cancelled;
            //    }
            //}
            //else
            //{
            //    // --- 普通基于点的族实例分支：使用 LocationPoint 和内置中心参照平面 ---
            //    LocationPoint locPoint = fi.Location as LocationPoint;
            //    if (locPoint == null)
            //    {
            //        TaskDialog.Show("错误", "所选族实例不是基于点的族。");
            //        return Result.Failed;
            //    }
            //    selPoint = new XYZ(locPoint.Point.X, locPoint.Point.Y, 0);

            //    XYZ handDir = new XYZ(fi.HandOrientation.X, fi.HandOrientation.Y, 0).Normalize();
            //    XYZ facingDir = new XYZ(fi.FacingOrientation.X, fi.FacingOrientation.Y, 0).Normalize();

            //    if (Math.Abs(handDir.DotProduct(gridDir)) > 0.9999)
            //    {
            //        fiRef = fi.GetReferences(FamilyInstanceReferenceType.CenterFrontBack).FirstOrDefault();
            //    }
            //    else if (Math.Abs(facingDir.DotProduct(gridDir)) > 0.9999)
            //    {
            //        fiRef = fi.GetReferences(FamilyInstanceReferenceType.CenterLeftRight).FirstOrDefault();
            //    }

            //    if (fiRef == null)
            //    {
            //        TaskDialog.Show("提示", "该族实例没有与所选轴网平行的内置中心参照平面。");
            //        return Result.Cancelled;
            //    }
            //}

            //// 3. 计算 selPoint 在轴线上的投影点 targetPoint（Z = 0）
            //IntersectionResult projResult = flatGridLine.Project(selPoint);
            //XYZ targetPoint = new XYZ(projResult.XYZPoint.X, projResult.XYZPoint.Y, 0);

            //// 4. 距离校验
            //if (selPoint.DistanceTo(targetPoint) < UnitUtils.ConvertToInternalUnits(1.0, UnitTypeId.Millimeters))
            //{
            //    TaskDialog.Show("提示", "参照面位于轴线上，距离为 0，无需标注。");
            //    return Result.Cancelled;
            //}

            //// 5. 构建尺寸线并创建标注
            //XYZ dimDir = targetPoint.Subtract(selPoint).Normalize();
            //XYZ midPoint = selPoint.Add(targetPoint).Multiply(0.5);
            //Line dimLine = Line.CreateUnbound(midPoint, dimDir);

            //ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
            //DimensionType dimType = doc.GetElement(defaultDimTypeId) as DimensionType;

            //using (Transaction t2 = new Transaction(doc, "族实例到轴线标注"))
            //{
            //    t2.Start();

            //    ReferenceArray ra = new ReferenceArray();
            //    ra.Append(fiRef);
            //    ra.Append(new Reference(tmpGrid));

            //    Dimension dim = doc.Create.NewDimension(activeView, dimLine, ra, dimType);
            //    if (dim == null)
            //    {
            //        t2.RollBack();
            //        TaskDialog.Show("错误", "尺寸标注创建失败。");
            //        return Result.Failed;
            //    }

            //    t2.Commit();
            //}


            return Result.Succeeded;
        }
        //1226 立面标记测试
        /// <summary>
        /// 检查立面与重复标记，无立面时生成默认四向立面，有重复时删除重复项
        /// </summary>
        private string CheckAndFixElevations(Document doc)
        {
            // 1. 获取用于定位的楼层平面视图（优先取最低标高的楼层平面）
            ViewPlan basePlan = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewPlan))
                .Cast<ViewPlan>()
                .Where(v => !v.IsTemplate && v.ViewType == ViewType.FloorPlan)
                .OrderBy(v => v.GenLevel?.Elevation ?? 0)
                .FirstOrDefault();

            if (basePlan == null)
            {
                throw new Exception("项目中未找到有效的楼层平面视图，无法定位或创建立面。");
            }

            // 2. 收集所有立面标记（ElevationMarker）
            List<ElevationMarker> allMarkers = new FilteredElementCollector(doc)
                .OfClass(typeof(ElevationMarker))
                .Cast<ElevationMarker>()
                .ToList();

            List<ElementId> idsToDelete = new List<ElementId>();
            List<(ElevationMarker Marker, XYZ Position)> validMarkers = new List<(ElevationMarker, XYZ)>();

            // 容差设为 150mm：同一位置 150mm 范围内的多个标记视为重复
            double tolerance = UnitUtils.ConvertToInternalUnits(150.0, UnitTypeId.Millimeters);

            foreach (ElevationMarker marker in allMarkers)
            {
                // 空标记（未关联任何立面视图）直接列入删除列表
                if (marker.CurrentViewCount == 0)
                {
                    idsToDelete.Add(marker.Id);
                    continue;
                }

                XYZ pos = GetMarkerPosition(doc, marker, basePlan);
                if (pos == null) continue;

                // 检查是否与已保留的标记位置重叠
                var duplicate = validMarkers.FirstOrDefault(m =>
                    new XYZ(m.Position.X, m.Position.Y, 0).DistanceTo(new XYZ(pos.X, pos.Y, 0)) < tolerance);

                if (duplicate.Marker != null)
                {
                    // 如果当前待删除的标记包含当前激活视图，则保留当前标记，转而删除之前的重复标记
                    if (IsActiveViewInMarker(doc, marker))
                    {
                        if (!IsActiveViewInMarker(doc, duplicate.Marker))
                        {
                            idsToDelete.Add(duplicate.Marker.Id);
                            validMarkers.Remove(duplicate);
                            validMarkers.Add((marker, pos));
                        }
                    }
                    else
                    {
                        idsToDelete.Add(marker.Id);
                    }
                }
                else
                {
                    validMarkers.Add((marker, pos));
                }
            }

            // 执行删除重复标记（删除 ElevationMarker 会自动删除其下挂载的立面视图）
            int deletedCount = 0;
            if (idsToDelete.Count > 0)
            {
                doc.Delete(idsToDelete);
                deletedCount = idsToDelete.Count;
            }

            // 3. 检查清理后是否还有立面视图
            bool hasAnyElevation = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewSection))
                .Cast<ViewSection>()
                .Any(v => !v.IsTemplate && v.ViewType == ViewType.Elevation);

            if (!hasAnyElevation)
            {
                CreateFourWayElevations(doc, basePlan, XYZ.Zero, 100);
                return $"清理重复/空标记 {deletedCount} 个；模型中无立面，已在默认原点生成四向立面。";
            }

            return deletedCount > 0
                ? $"已检测并删除 {deletedCount} 个重复或空立面标记。"
                : "模型中已存在立面，未发现重复标记。";
        }
        /// <summary>
        /// 在指定位置生成四向立面并按方向命名
        /// </summary>
        private void CreateFourWayElevations(Document doc, ViewPlan planView, XYZ origin, int initialScale)
        {
            // 优先查找“建筑立面”类型，找不到则取第一个 Elevation 类型
            List<ViewFamilyType> elevTypes = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewFamilyType))
                .Cast<ViewFamilyType>()
                .Where(t => t.ViewFamily == ViewFamily.Elevation)
                .ToList();

            ViewFamilyType elevType = elevTypes.FirstOrDefault(t => t.Name.Contains("建筑") || t.Name.Contains("Building"))
                                      ?? elevTypes.FirstOrDefault();

            if (elevType == null)
            {
                throw new Exception("项目中未找到立面视图族类型（ViewFamily.Elevation）。");
            }

            ElevationMarker marker = ElevationMarker.CreateElevationMarker(doc, elevType.Id, origin, initialScale);

            // 收集已有视图名称，避免重名报错
            HashSet<string> existingViewNames = new FilteredElementCollector(doc)
                .OfClass(typeof(View))
                .Cast<View>()
                .Select(v => v.Name)
                .ToHashSet();

            // 依次创建 0, 1, 2, 3 四个方向的立面
            for (int i = 0; i < 4; i++)
            {
                ViewSection elevView = marker.CreateElevation(doc, planView.Id, i);
                string targetName = GetElevationDirectionName(elevView.ViewDirection);

                if (!string.IsNullOrEmpty(targetName) && !existingViewNames.Contains(targetName))
                {
                    elevView.Name = targetName;
                    existingViewNames.Add(targetName);
                }
            }
        }
        /// <summary>
        /// 获取立面标记的坐标位置
        /// </summary>
        private XYZ GetMarkerPosition(Document doc, ElevationMarker marker, ViewPlan planView)
        {
            if (marker.Location is LocationPoint lp)
            {
                return lp.Point;
            }

            BoundingBoxXYZ bbox = marker.get_BoundingBox(planView);
            if (bbox != null)
            {
                return (bbox.Min + bbox.Max) / 2.0;
            }

            // 兜底：通过标记下挂载的第一个立面视图获取 Origin
            for (int i = 0; i < 4; i++)
            {
                ElementId viewId = marker.GetViewId(i);
                if (viewId != ElementId.InvalidElementId)
                {
                    if (doc.GetElement(viewId) is ViewSection view)
                    {
                        return view.Origin;
                    }
                }
            }

            return null;
        }
        /// <summary>
        /// 判断当前激活视图是否属于该立面标记（防止误删激活视图报错）
        /// </summary>
        private bool IsActiveViewInMarker(Document doc, ElevationMarker marker)
        {
            ElementId activeId = doc.ActiveView?.Id;
            if (activeId == null) return false;

            for (int i = 0; i < 4; i++)
            {
                if (marker.GetViewId(i) == activeId) return true;
            }
            return false;
        }
        /// <summary>
        /// 根据视图方向返回中文立面名称（Revit中 ViewDirection 指向观察者）
        /// </summary>
        private string GetElevationDirectionName(XYZ viewDir)
        {
            if (viewDir.IsAlmostEqualTo(XYZ.BasisX)) return "东立面";
            if (viewDir.IsAlmostEqualTo(-XYZ.BasisY)) return "南立面";
            if (viewDir.IsAlmostEqualTo(-XYZ.BasisX)) return "西立面";
            if (viewDir.IsAlmostEqualTo(XYZ.BasisY)) return "北立面";
            return null;
        }


        //1225 claude出的测试代码
        private void DumpDimensionState(Document doc, View view, ElementId dimId)
        {
            Dimension dim = doc.GetElement(dimId) as Dimension;
            if (dim == null) { TaskDialog.Show("诊断", "标注元素已不存在（被回滚/删除）"); return; }

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"OwnerViewId = {dim.OwnerViewId}  (当前视图 {view.Id})");
            sb.AppendLine($"IsHidden(view) = {dim.IsHidden(view)}");
            sb.AppendLine($"Value = {dim.Value}");

            BoundingBoxXYZ bb = dim.get_BoundingBox(view);
            sb.AppendLine($"BBox = {(bb == null ? "null → 该视图里根本没绘制" : $"{bb.Min} ~ {bb.Max}")}");

            // 打印它参照的元素在该视图里是否可见
            if (dim.References != null)
            {
                foreach (Reference r in dim.References)
                {
                    Element e = doc.GetElement(r.ElementId);
                    sb.AppendLine($"ref → {e?.GetType().Name} {r.ElementId}  IsHidden={e?.IsHidden(view)}");
                }
            }
            TaskDialog.Show("诊断", sb.ToString());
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
