//ObserverableObject
//service.Update(++index, id.Value.ToString());
//set => SetProperty(ref _maximum, value);
// string message = string.Empty;

using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using CreatePipe.filter;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CreatePipe
{
    //官方示例综合索引
    [Transaction(TransactionMode.Manual)]
    public class Test10_0818 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Autodesk.Revit.DB.Document doc = uiDoc.Document;
            Autodesk.Revit.DB.View activeView = uiDoc.ActiveView;
            UIApplication uiApp = commandData.Application;


            ////1226 实例族与轴线间距标注 OK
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
            //if (fi == null || tmpGrid == null)
            //{
            //    TaskDialog.Show("错误", "请选择一个族实例和一根轴网。");
            //    return Result.Failed;
            //}
            //// 1. 获取族实例的 LocationPoint，并强制 Z = 0
            //LocationPoint locPoint = fi.Location as LocationPoint;
            //if (locPoint == null)
            //{
            //    TaskDialog.Show("错误", "所选族实例不是基于点的族。");
            //    return Result.Failed;
            //}
            //XYZ selPoint = new XYZ(locPoint.Point.X, locPoint.Point.Y, 0);
            //// 2. 获取轴网曲线（只考虑直线轴网），强制投影到 Z = 0 平面
            //Curve gridCurve = tmpGrid.Curve;
            //if (!(gridCurve is Line))
            //{
            //    TaskDialog.Show("提示", "当前仅支持直线轴网的标注。");
            //    return Result.Cancelled;
            //}
            //XYZ p0 = new XYZ(gridCurve.GetEndPoint(0).X, gridCurve.GetEndPoint(0).Y, 0);
            //XYZ p1 = new XYZ(gridCurve.GetEndPoint(1).X, gridCurve.GetEndPoint(1).Y, 0);
            //Line flatGridLine = Line.CreateUnbound(p0, p1.Subtract(p0).Normalize());
            //// 计算 selPoint 在轴线上的投影点 targetPoint（Z = 0）
            //IntersectionResult projResult = flatGridLine.Project(selPoint);
            //XYZ targetPoint = new XYZ(projResult.XYZPoint.X, projResult.XYZPoint.Y, 0);
            //// 3. 距离校验：防止族实例正好位于轴线上导致零向量退化
            //if (selPoint.DistanceTo(targetPoint) < UnitUtils.ConvertToInternalUnits(1.0, UnitTypeId.Millimeters))
            //{
            //    TaskDialog.Show("提示", "族实例位于轴线上，距离为 0，无需标注。");
            //    return Result.Cancelled;
            //}
            //// 4. 计算标注方向与辅助线方向（辅助线方向与 Grid 平行）
            //XYZ dimDir = targetPoint.Subtract(selPoint).Normalize();
            //XYZ gridDir = flatGridLine.Direction.Normalize();
            //// 使用 selPoint 与 targetPoint 的中点构建尺寸线
            //XYZ midPoint = selPoint.Add(targetPoint).Multiply(0.5);
            //Line dimLine = Line.CreateUnbound(midPoint, dimDir);
            //// 获取默认线性标注类型（可根据需要替换为自定义 DimensionType）
            //ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
            //DimensionType dimType = doc.GetElement(defaultDimTypeId) as DimensionType;
            //// 1. 获取族实例的局部 X 轴 (HandOrientation) 和 Y 轴 (FacingOrientation)，投影到 Z=0 平面
            //XYZ handDir = new XYZ(fi.HandOrientation.X, fi.HandOrientation.Y, 0).Normalize();
            //XYZ facingDir = new XYZ(fi.FacingOrientation.X, fi.FacingOrientation.Y, 0).Normalize();
            //Reference fiRef = null;
            //// 2. 判断族的哪个内置参照平面与 Grid 平行（点积绝对值接近 1 表示平行）
            //// 注：CenterFrontBack 参照平面沿局部 X 轴 (HandOrientation) 方向
            ////     CenterLeftRight 参照平面沿局部 Y 轴 (FacingOrientation) 方向
            //if (Math.Abs(handDir.DotProduct(gridDir)) > 0.9999)
            //{
            //    fiRef = fi.GetReferences(FamilyInstanceReferenceType.CenterFrontBack).FirstOrDefault();
            //}
            //else if (Math.Abs(facingDir.DotProduct(gridDir)) > 0.9999)
            //{
            //    fiRef = fi.GetReferences(FamilyInstanceReferenceType.CenterLeftRight).FirstOrDefault();
            //}
            //// 3. 检查是否成功获取到平行的内置参照
            //if (fiRef == null)
            //{
            //    TaskDialog.Show("提示", "该族实例没有与所选轴网平行的内置中心参照平面（可能是斜交或族未定义中心参照）。");
            //    return Result.Cancelled;
            //}
            //// 4. 直接使用内置参照创建标注（无需新建任何 DetailCurve）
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
            ////例程结束

            ////1226 在平面使用DetailCurve标注尺寸 单点标注.OK
            //var selectedRef = uiDoc.Selection.PickObject(ObjectType.Element, new GridFilter(), "请框选需要标注的轴线");
            //Grid tmpGrid = doc.GetElement(selectedRef) as Grid;
            //Line tempLine = tmpGrid.Curve as Line;
            //tempLine.MakeUnbound();
            //XYZ selPoint = uiDoc.Selection.PickPoint(ObjectSnapTypes.None, "选择尺寸放置点");
            ////优先平面处理
            //selPoint = new XYZ(selPoint.X, selPoint.Y, 0);
            //XYZ targetPoint = tempLine.Project(selPoint).XYZPoint;
            //// 获取线性尺寸标注的默认类型ID
            //ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
            //DimensionType dimType = doc.GetElement(defaultDimTypeId) as DimensionType;
            //// 1. 优先使用楼层平面的标高（GenLevel.Elevation），避免 Origin.Z 超出视图范围导致标注被隐藏
            //double zElev = (activeView is ViewPlan viewPlan && viewPlan.GenLevel != null)
            //    ? viewPlan.GenLevel.Elevation
            //    : activeView.Origin.Z;
            //// 1. 确保平面原点 Z 与点一致，或直接将点投影到 activeView.Origin 所在平面
            //XYZ viewDir = activeView.ViewDirection.Normalize();
            ////double zElev = activeView.Origin.Z;
            //selPoint = new XYZ(selPoint.X, selPoint.Y, zElev);
            //targetPoint = new XYZ(targetPoint.X, targetPoint.Y, zElev);
            //XYZ dimDir = targetPoint.Subtract(selPoint).Normalize();
            //Line dimLine = Line.CreateUnbound(selPoint, dimDir);
            //// 辅助线方向：在平面内垂直于 dimDir（即平行于轴线方向）
            //XYZ auxDir = viewDir.CrossProduct(dimDir).Normalize();

            //using (Transaction t2 = new Transaction(doc, "轴线标注"))
            //{
            //    t2.Start();
            //    Plane plane = Plane.CreateByNormalAndOrigin(viewDir, activeView.Origin);
            //    SketchPlane skPlane = SketchPlane.Create(doc, plane);
            //    double ext = 0.35;
            //    // 两条辅助线均沿 auxDir 方向生成，完全处于 skPlane 平面内
            //    Line auxLine1 = Line.CreateBound(selPoint.Subtract(auxDir.Multiply(ext)), selPoint.Add(auxDir.Multiply(ext)));
            //    Line auxLine2 = Line.CreateBound(targetPoint.Subtract(auxDir.Multiply(ext)), targetPoint.Add(auxDir.Multiply(ext)));
            //    //ModelCurve mc1 = doc.Create.NewModelCurve(auxLine1, skPlane);
            //    //ModelCurve mc2 = doc.Create.NewModelCurve(auxLine2, skPlane);
            //    //Reference ref1 = mc1.GeometryCurve.Reference;
            //    //Reference ref2 = mc2.GeometryCurve.Reference;
            //    //if (ref1 == null || ref2 == null)
            //    //{
            //    //    t2.RollBack();
            //    //    TaskDialog.Show("错误", "无法获取辅助模型线的有效引用。");
            //    //    return Result.Failed;
            //    //}
            //    //// 校验两条辅助线均平行于 auxDir（垂直于标注方向 dimDir）
            //    //XYZ d1 = mc1.GeometryCurve.GetEndPoint(1).Subtract(mc1.GeometryCurve.GetEndPoint(0)).Normalize();
            //    //XYZ d2 = mc2.GeometryCurve.GetEndPoint(1).Subtract(mc2.GeometryCurve.GetEndPoint(0)).Normalize();
            //    //const double tol = 1e-6;
            //    //if (d1.CrossProduct(auxDir).GetLength() > tol || d2.CrossProduct(auxDir).GetLength() > tol)
            //    //{
            //    //    t2.RollBack();
            //    //    TaskDialog.Show("错误", "辅助线方向异常，已取消标注。");
            //    //    return Result.Failed;
            //    //}
            //    //doc.Regenerate();
            //    //ReferenceArray referenceArray1 = new ReferenceArray();
            //    //referenceArray1.Append(ref1);
            //    //referenceArray1.Append(ref2);
            //    // 2. 创建详图线并设为不可见线样式
            //    DetailCurve dc1 = doc.Create.NewDetailCurve(activeView, auxLine1);
            //    DetailCurve dc2 = doc.Create.NewDetailCurve(activeView, auxLine2);
            //    doc.Regenerate();
            //    // 3. 正常创建标注
            //    ReferenceArray ra = new ReferenceArray();
            //    ra.Append(dc1.GeometryCurve.Reference);
            //    ra.Append(dc2.GeometryCurve.Reference);
            //    //doc.Create.NewDimension(activeView, dimLine, referenceArray1, dimType);
            //    //Dimension dim = doc.Create.NewDimension(activeView, dimLine, referenceArray1);
            //    Dimension dim = doc.Create.NewDimension(activeView, dimLine, ra);
            //    //if (dim != null && !dim.AreReferencesAvailable)
            //    //{
            //    //    TaskDialog.Show("tt", "uPASS");
            //    //    ReferenceArray refsFromDim = dim.References;
            //    //    doc.Delete(dim.Id);
            //    //    dim = doc.Create.NewDimension(activeView, dimLine, refsFromDim, dimType);
            //    //}
            //    t2.Commit();
            //    ////DumpDimensionState(doc, activeView, dim.Id);
            //}
            //例程结束

            //1222 临时放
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



            ////1220 轴网内item查询
            //try
            //{
            //    IList<Reference> references = uiDoc.Selection.PickObjects(ObjectType.Element, new GridFilter(), "请选择要清理轴号的多个轴网");
            //    if (references == null || references.Count != 2) return Result.Cancelled;
            //    var straightGridRefs = new List<(Reference Ref, Grid Grid, Line Line)>();
            //    foreach (Reference reference in references)
            //    {
            //        Grid grid = doc.GetElement(reference) as Grid;
            //        if (grid?.Curve is Line line)
            //        {
            //            straightGridRefs.Add((reference, grid, line));
            //        }
            //        else
            //        {
            //            return Result.Failed;
            //        }
            //    }
            //    List<(Reference Ref, Grid Grid, Line Line)> retainedGridRefs = null;
            //    int maxParallelCount = 0;
            //    foreach (var candidate in straightGridRefs)
            //    {
            //        var parallelGroup = straightGridRefs.Where(item => candidate.Line.IsParallelTo(item.Line)).ToList();
            //        if (parallelGroup.Count > maxParallelCount)
            //        {
            //            maxParallelCount = parallelGroup.Count;
            //            retainedGridRefs = parallelGroup;
            //        }
            //    }
            //    //TaskDialog.Show("tt", maxParallelCount.ToString());
            //    Grid grid1 = doc.GetElement(retainedGridRefs.FirstOrDefault().Ref) as Grid;
            //    Grid grid2 = doc.GetElement(retainedGridRefs.Last().Ref) as Grid;
            //    Line line1 = grid1.Curve as Line;
            //    Line line2 = grid2.Curve as Line;
            //    if (line1 == null || line2 == null)
            //    {
            //        TaskDialog.Show("错误", "暂仅支持直线轴线！");
            //        return Result.Failed;
            //    }
            //    // 2. 验证平行性 (忽略Z轴差异)
            //    XYZ dir1 = new XYZ(line1.Direction.X, line1.Direction.Y, 0).Normalize();
            //    XYZ dir2 = new XYZ(line2.Direction.X, line2.Direction.Y, 0).Normalize();
            //    // 叉积接近0即为平行
            //    if (Math.Abs(dir1.CrossProduct(dir2).Z) > 1e-4)
            //    {
            //        TaskDialog.Show("错误", "所选的两条轴线不平行，请重新选择！");
            //        return Result.Failed;
            //    }
            //    // 3. 构建法向量并计算两根轴线在一维轴上的投影
            //    // 法向量 Normal = (-dir.Y, dir.X, 0)
            //    XYZ normal = new XYZ(-dir1.Y, dir1.X, 0).Normalize();
            //    XYZ p1 = line1.GetEndPoint(0);
            //    XYZ p2 = line2.GetEndPoint(0);
            //    double d1 = DotProduct2D(p1, normal);
            //    double d2 = DotProduct2D(p2, normal);
            //    double minD = Math.Min(d1, d2);
            //    double maxD = Math.Max(d1, d2);
            //    // 4. 收集当前视图或模型中的物理构件
            //    FilteredElementCollector collector = new FilteredElementCollector(doc, doc.ActiveView.Id);
            //    IList<Element> allElements = collector
            //        .WhereElementIsNotElementType()
            //        .Where(e => e.Category != null && e.Category.CategoryType == CategoryType.Model &&
            //        e.Location != null && !(e is Grid) && !(e is Level))
            //        .ToList();
            //    List<QueryResult> results = new List<QueryResult>();
            //    // 4. 开始事务生成尺寸标注
            //    using (Transaction trans = new Transaction(doc, "自动生成轴线间距标注"))
            //    {
            //        trans.Start();
            //        // 5. 遍历构件，提取点并做区间判定
            //        foreach (Element elem in allElements)
            //        {
            //            // 排除轴线本身
            //            if (elem.Id == grid1.Id || elem.Id == grid2.Id) continue;
            //            XYZ elementPoint = null;
            //            // A. 可载入族（通常基于点）
            //            if (elem.Location is LocationPoint locPoint)
            //            {
            //                elementPoint = locPoint.Point;
            //            }
            //            // B. 系统族（通常基于线）
            //            else if (elem.Location is LocationCurve locCurve)
            //            {
            //                if (locCurve.Curve is Line elemLine)
            //                {
            //                    XYZ elemDir = new XYZ(elemLine.Direction.X, elemLine.Direction.Y, 0).Normalize();
            //                    // 判断系统族构件是否与轴线平行
            //                    if (Math.Abs(elemDir.CrossProduct(dir1).Z) < 1e-4)
            //                    {
            //                        // 平行则取其中点（或线上任意点）判定位置
            //                        elementPoint = elemLine.Evaluate(0.5, true);
            //                    }
            //                }
            //            }
            //            if (elementPoint == null) continue;
            //            // 投影构件点到法向量
            //            double dElem = DotProduct2D(elementPoint, normal);
            //            // 判断是否在两条轴线之间 (考虑浮点精度微小容差)
            //            double tolerance = 1e-5;
            //            if (dElem >= (minD - tolerance) && dElem <= (maxD + tolerance))
            //            {
            //                // 计算到两条轴线的水平垂直距离（一维投影绝对值差）
            //                double dist1 = Math.Abs(dElem - d1);
            //                double dist2 = Math.Abs(dElem - d2);
            //                // 转换英尺为毫米展示
            //                double dist1_mm = UnitUtils.ConvertFromInternalUnits(dist1, UnitTypeId.Millimeters);
            //                double dist2_mm = UnitUtils.ConvertFromInternalUnits(dist2, UnitTypeId.Millimeters);
            //                string closerGridName = dist1 < dist2 ? grid1.Name : grid2.Name;
            //                results.Add(new QueryResult
            //                {
            //                    ElementId = elem.Id,
            //                    CategoryName = elem.Category.Name,
            //                    DistToGrid1_mm = dist1_mm,
            //                    DistToGrid2_mm = dist2_mm,
            //                    CloserGridName = closerGridName
            //                });
            //                //// 获取轴线本身的标注引用（Reference）
            //                //Reference grid1Ref = GetGridReference(grid1, activeView);
            //                //Reference grid2Ref = GetGridReference(grid2, activeView);
            //                //// 选择最近的轴线及引用
            //                //Reference targetGridRef = dist1 < dist2 ? grid1Ref : grid2Ref;
            //                ////Reference elemRef = null;
            //                ////// A. 可载入族（停车场、风口、柱等）
            //                ////if (elem is FamilyInstance fi)
            //                ////{
            //                ////    if (fi.Location is LocationPoint locPoint2)
            //                ////    {
            //                ////        elementPoint = locPoint2.Point;
            //                ////        elemRef = GetParallelFamilyReference(fi, dir1);
            //                ////    }
            //                ////}
            //                ////// B. 线性系统族（墙等）
            //                ////else if (elem.Location is LocationCurve locCurve && locCurve.Curve is Line elemLine)
            //                ////{
            //                ////    XYZ elemDir = new XYZ(elemLine.Direction.X, elemLine.Direction.Y, 0).Normalize();
            //                ////    if (Math.Abs(elemDir.CrossProduct(dir1).Z) < 1e-4) // 平行
            //                ////    {
            //                ////        elementPoint = elemLine.Evaluate(0.5, true);
            //                ////        elemRef = locCurve.Curve.Reference;
            //                ////    }
            //                ////}
            //                ////// 关键：任一引用为空或同一元素，直接跳过，避免 Invalid number of references
            //                ////if (elementPoint == null || elemRef == null || targetGridRef == null) continue;
            //                ////if (elemRef.ElementId == targetGridRef.ElementId) continue;
            //                ////ReferenceArray refArray = new ReferenceArray();
            //                ////refArray.Append(targetGridRef);
            //                ////refArray.Append(elemRef);
            //                ////if (refArray.Size < 2) continue;
            //                ////// 加长尺寸线，并统一到构件所在 Z 平面，确保与两个引用都能关联
            //                ////XYZ dimLineStart = new XYZ(elementPoint.X, elementPoint.Y, elementPoint.Z);
            //                ////XYZ dimLineEnd = new XYZ(
            //                ////    elementPoint.X + normal.X * 100.0,
            //                ////    elementPoint.Y + normal.Y * 100.0,
            //                ////    elementPoint.Z);
            //                ////Line dimLine = Line.CreateUnbound(dimLineStart, dimLineEnd);
            //                ////ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
            //                ////DimensionType defaultDimType = doc.GetElement(defaultDimTypeId) as DimensionType;
            //                ////if (defaultDimType != null)
            //                ////    doc.Create.NewDimension(activeView, dimLine, refArray, defaultDimType);
            //                ////else
            //                ////    doc.Create.NewDimension(activeView, dimLine, refArray);
            //                ////最近的轴线及引用 Reference targetGridRef
            //                //Reference elemRef = null;
            //                //// A. 可载入族（停车场、风口、柱等）
            //                //if (elem is FamilyInstance fi)
            //                //{
            //                //    if (fi.Location is LocationPoint locPoint2)
            //                //    {
            //                //        elementPoint = locPoint2.Point;
            //                //        // 获取与轴线平行的中心参考面（优先判断平行方向的基准面）
            //                //        elemRef = GetParallelFamilyReference(fi, dir1);
            //                //        //if (elemRef == null)
            //                //        //{
            //                //        //    TaskDialog.Show("tt", "unPASS"+elem.Id.ToString());
            //                //        //}
            //                //        XYZ selPoint = elementPoint;
            //                //        ReferenceArray refArray = new ReferenceArray();
            //                //        Grid grid = doc.GetElement(targetGridRef) as Grid;
            //                //        if (grid != null && grid.Curve is Line)
            //                //        {
            //                //            refArray.Append(targetGridRef);
            //                //        }
            //                //        Line tempLine = grid.Curve as Line;
            //                //        //无限延长线保证放置点投影到线上
            //                //        tempLine.MakeUnbound();
            //                //        //点Z值坐标调0，轴网基准在0
            //                //        selPoint = new XYZ(selPoint.X, selPoint.Y, 0);
            //                //        //取投影点
            //                //        XYZ targetPoint = tempLine.Project(selPoint).XYZPoint;
            //                //        //两点确定方向向量，转为单位向量
            //                //        XYZ direction = (targetPoint - selPoint).Normalize();
            //                //        //创建标注线
            //                //        Line dimLine = Line.CreateUnbound(selPoint, direction);
            //                //        // 获取线性尺寸标注的默认类型ID
            //                //        ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
            //                //        DimensionType defaultDimType = doc.GetElement(defaultDimTypeId) as DimensionType;
            //                //        doc.Create.NewDimension(activeView, dimLine, refArray, defaultDimType);
            //                //        //if (defaultDimType != null)
            //                //        //    doc.Create.NewDimension(activeView, dimLine, refArray, defaultDimType);
            //                //        //else
            //                //        //    doc.Create.NewDimension(activeView, dimLine, refArray);
            //                //    }
            //                //}
            //                //// B. 线性系统族（墙等）
            //                //else if (elem.Location is LocationCurve locCurve && locCurve.Curve is Line elemLine)
            //                //{
            //                //    TaskDialog.Show("tt", "PASS");
            //                //    //XYZ elemDir = new XYZ(elemLine.Direction.X, elemLine.Direction.Y, 0).Normalize();
            //                //    //if (Math.Abs(elemDir.CrossProduct(dir1).Z) < 1e-4) // 平行
            //                //    //{
            //                //    //    elementPoint = elemLine.Evaluate(0.5, true);
            //                //    //    elemRef = locCurve.Curve.Reference;
            //                //    //}
            //                //}
            //                ////// 使用筛选后的轴网和 Reference 继续后续标注逻辑
            //                ////List<Grid> grids = retainedGridRefs.Select(item => item.Grid).ToList();
            //                ////List<Reference> refsForDimension = retainedGridRefs.Select(item => item.Ref).ToList();
            //                ////// 例如，后续构造尺寸引用时使用 refsForDimension，
            //                //////标注放置点设置为无捕捉，选择放置点
            //                ////XYZ selPoint = uiDoc.Selection.PickPoint(ObjectSnapTypes.None, "选择尺寸放置点");
            //                //////标注引用集合
            //                ////ReferenceArray referenceArray1 = new ReferenceArray();
            //                ////foreach (var g in refsForDimension)
            //                ////{
            //                ////    Grid grid = doc.GetElement(g) as Grid;
            //                ////    if (grid != null && grid.Curve is Line)
            //                ////    {
            //                ////        referenceArray1.Append(g);
            //                ////    }
            //                ////}
            //                //////取任意轴网定位线，拾取点作垂涎，以此为尺寸标注线
            //                ////Grid tmpGrid = doc.GetElement(refsForDimension.FirstOrDefault()) as Grid;
            //                ////Line tempLine = tmpGrid.Curve as Line;
            //                //////无限延长线保证放置点投影到线上
            //                ////tempLine.MakeUnbound();
            //                //////点Z值坐标调0，轴网基准在0
            //                ////selPoint = new XYZ(selPoint.X, selPoint.Y, 0);
            //                //////取投影点
            //                ////XYZ targetPoint = tempLine.Project(selPoint).XYZPoint;
            //                //////两点确定方向向量，转为单位向量
            //                ////XYZ direction = (targetPoint - selPoint).Normalize();
            //                //////创建标注线
            //                ////Line dimLine = Line.CreateUnbound(selPoint, direction);

            //                ////// 无有效定位点或无有效几何引用则跳过
            //                ////if (elementPoint == null || elemRef == null) continue;
            //                ////// 组装 ReferenceArray
            //                ////ReferenceArray refArray = new ReferenceArray();
            //                ////refArray.Append(targetGridRef);
            //                ////refArray.Append(elemRef);
            //                ////TaskDialog.Show("tt", refArray.Size.ToString());
            //                ////// 创建尺寸界线（必须垂直于轴线方向，即沿法向 normal）
            //                ////XYZ dimLineStart = elementPoint;
            //                ////XYZ dimLineEnd = elementPoint + normal * 10.0; // 虚拟引线
            //                ////Line dimLine = Line.CreateBound(dimLineStart, dimLineEnd);
            //                ////// 获取线性尺寸标注的默认类型ID
            //                ////ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
            //                ////DimensionType defaultDimType = doc.GetElement(defaultDimTypeId) as DimensionType;
            //                ////if (defaultDimType != null)
            //                ////    doc.Create.NewDimension(activeView, dimLine, refArray, defaultDimType);
            //                ////else
            //                ////    doc.Create.NewDimension(activeView, dimLine, refArray);
            //            }
            //        }
            //        trans.Commit();
            //    }
            //    // 6. 输出结果
            //    StringBuilder sb = new StringBuilder();
            //    sb.AppendLine($"在轴线 [{grid1.Name}] 和 [{grid2.Name}] 之间找到 {results.Count} 个构件：\n");
            //    foreach (var r in results.Take(15)) // 截取前15条展示
            //    {
            //        sb.AppendLine($"ID: {r.ElementId.IntegerValue} [{r.CategoryName}] -> 更靠近轴线: [{r.CloserGridName}] " +
            //                      $"(距{grid1.Name}: {r.DistToGrid1_mm:F0}mm, 距{grid2.Name}: {r.DistToGrid2_mm:F0}mm)");
            //    }
            //    if (results.Count > 15)
            //    {
            //        sb.AppendLine($"... 还有 {results.Count - 15} 个构件未全部列出。");
            //    }
            //    TaskDialog.Show("查询结果", sb.ToString());
            //}
            //catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            //{
            //    return Result.Cancelled;
            //}
            //catch (Exception ex)
            //{
            //    TaskDialog.Show("tt", ex.Message);
            //    return Result.Failed;
            //} 

            ////1201 重新实现拾取构件翻模
            //try
            //{
            //    if (doc.ActiveView.ViewType != ViewType.FloorPlan)
            //    {
            //        TaskDialog.Show("错误", $"请在平面视图执行本操作。");
            //        return Result.Cancelled;
            //    }
            //    using (Transaction ts = new Transaction(doc, "从CAD生成柱子"))
            //    {
            //        ts.Start();
            //        Reference r = uiDoc.Selection.PickObject(ObjectType.PointOnElement, "请拾取一个代表柱子的CAD图元");
            //        Element cadLink = doc.GetElement(r);
            //        GeometryObject pickedGeoObj = cadLink.GetGeometryObjectFromReference(r);
            //        if (pickedGeoObj == null || pickedGeoObj.GraphicsStyleId == ElementId.InvalidElementId)
            //        {
            //            TaskDialog.Show("错误", "无法获取有效的图形样式信息。");
            //            return Result.Failed;
            //        }
            //        ElementId graphicsStyleId = pickedGeoObj.GraphicsStyleId;
            //        GeometryElement geoElem = cadLink.get_Geometry(new Options());
            //        int createdRectCount = 0;
            //        int createdRoundCount = 0;
            //        // 使用 SelectMany 遍历所有几何实例
            //        foreach (var inst in geoElem.OfType<GeometryInstance>())
            //        {
            //            Transform transform = inst.Transform;
            //            GeometryElement instGeo = inst.GetInstanceGeometry();
            //            // --- 1. 处理闭合多段线（生成矩形柱） ---
            //            var polyLinesOnLayer = instGeo.OfType<PolyLine>()
            //                .Where(pl => pl.GraphicsStyleId == graphicsStyleId);
            //            foreach (var polyLine in polyLinesOnLayer)
            //            {
            //                IList<XYZ> points = polyLine.GetCoordinates();
            //                // 正确的闭合判断
            //                bool isClosed = points.Count > 2 && points[0].IsAlmostEqualTo(points[points.Count - 1]);
            //                if (!isClosed) continue;
            //                Outline outline = polyLine.GetOutline();
            //                double b = Math.Abs(outline.MaximumPoint.X - outline.MinimumPoint.X);
            //                double h = Math.Abs(outline.MaximumPoint.Y - outline.MinimumPoint.Y);
            //                XYZ centerInCad = (outline.MaximumPoint + outline.MinimumPoint) / 2.0;
            //                XYZ centerInRevit = transform.OfPoint(centerInCad);
            //                FamilySymbol columnSymbol = CreateOrGetRectangularColumnSymbol(doc, "CADC_结构_混凝土矩形柱", b, h, ts);
            //                if (columnSymbol != null)
            //                {
            //                    CreateColumnInstance(doc, centerInRevit, columnSymbol);
            //                    createdRectCount++;
            //                }
            //                else return Result.Failed;
            //            }
            //            // --- 2. 处理圆（生成圆柱） ---
            //            var arcsOnLayer = instGeo.OfType<Arc>().Where(a => a.GraphicsStyleId == graphicsStyleId);
            //            foreach (var arc in arcsOnLayer)
            //            {
            //                // 判断是否为一个完整的圆
            //                // 一个完整的圆，其起点和终点在参数上相差2*PI，或者它是一个无边界的圆弧
            //                bool isFullCircle = !arc.IsBound || arc.GetEndPoint(0).IsAlmostEqualTo(arc.GetEndPoint(1));
            //                if (!isFullCircle) continue;
            //                double diameter = arc.Radius * 2;
            //                XYZ centerInCad = arc.Center;
            //                XYZ centerInRevit = transform.OfPoint(centerInCad);
            //                FamilySymbol columnSymbol = CreateOrGetRoundColumnSymbol(doc, "CADC_结构_混凝土圆形柱", diameter, ts);
            //                if (columnSymbol != null)
            //                {
            //                    CreateColumnInstance(doc, centerInRevit, columnSymbol);
            //                    createdRoundCount++;
            //                }
            //                else return Result.Failed;
            //            }
            //        }
            //        if (createdRectCount == 0 && createdRoundCount == 0)
            //        {
            //            ts.RollBack(); // 没创建任何东西，回滚事务
            //            TaskDialog.Show("提示", "在所选图层上未找到任何可识别的闭合多段线或圆。");
            //            return Result.Cancelled;
            //        }
            //        ts.Commit();
            //        TaskDialog.Show("成功", $"操作完成！\n创建了 {createdRectCount} 个矩形柱。\n创建了 {createdRoundCount} 个圆形柱。");
            //        return Result.Succeeded;
            //    }
            //}
            //catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            //{
            //    return Result.Cancelled;
            //}
            //catch (Exception ex)
            //{
            //    message = ex.Message;
            //    // 确保在发生异常时回滚事务（如果它还未提交或回滚）
            //    // using语句会自动处理，但明确一下逻辑
            //    TaskDialog.Show("致命错误", $"执行过程中发生错误: {ex.Message}");
            //    return Result.Failed;
            //}


            //1201
            //TestWindow testWindow = new TestWindow(uiApp);
            //testWindow.ShowDialog();

            ////1029 房间处理三角重
            //if (!(view is ViewPlan))
            //{
            //    TaskDialog.Show("房间检查", "请在平面视图中运行此命令。");
            //    return Result.Cancelled;
            //}

            //Room room;
            //try
            //{
            //    Reference reference = uiDoc.Selection.PickObject(
            //        ObjectType.Element,
            //        new RoomSelectionFilter(),
            //        "请选择一个房间");

            //    room = doc.GetElement(reference) as Room;
            //}
            //catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            //{
            //    return Result.Cancelled;
            //}

            //if (room == null || room.Area <= 0)
            //{
            //    TaskDialog.Show("房间检查", "所选对象不是有效房间，或房间面积为零。");
            //    return Result.Failed;
            //}

            //List<XYZ> polygon;
            //string error;
            //if (!TryGetRoomPolygon(room, out polygon, out error))
            //{
            //    TaskDialog.Show("房间预检失败", error);
            //    return Result.Failed;
            //}

            //List<Triangle> triangles;
            //if (!TryTriangulate(polygon, out triangles, out error))
            //{
            //    TaskDialog.Show("三角剖分失败", error);
            //    return Result.Failed;
            //}

            //List<int> guardVertices;
            //if (!TryThreeColor(triangles, polygon.Count, out guardVertices, out error))
            //{
            //    TaskDialog.Show("三色染色失败", error);
            //    return Result.Failed;
            //}

            //double triangulatedArea = triangles.Sum(t =>
            //    Math.Abs(Cross(
            //        polygon[t.A],
            //        polygon[t.B],
            //        polygon[t.C])) * 0.5);

            //double roomArea = room.Area;
            //double areaTolerance = Math.Max(0.01, roomArea * 1e-6);

            //if (Math.Abs(triangulatedArea - roomArea) > areaTolerance)
            //{
            //    TaskDialog.Show(
            //        "面积校验失败",
            //        "三角形面积与 Room.Area 差异超过容差。\n" +
            //        "Room.Area: " + roomArea.ToString("F4") + " ft²\n" +
            //        "三角形面积: " + triangulatedArea.ToString("F4") + " ft²\n" +
            //        "差值: " + Math.Abs(triangulatedArea - roomArea).ToString("F4") + " ft²\n\n" +
            //        "可能原因：轮廓离散精度不足，或房间边界不符合简单多边形要求。");
            //    return Result.Failed;
            //}

            //using (Transaction tx = new Transaction(doc, "房间三角剖分与守卫检查"))
            //{
            //    tx.Start();

            //    Plane plane = Plane.CreateByNormalAndOrigin(
            //        XYZ.BasisZ,
            //        polygon[0]);

            //    SketchPlane sketchPlane = SketchPlane.Create(doc, plane);

            //    foreach (Triangle triangle in triangles)
            //    {
            //        AddDetailLine(doc, view, sketchPlane,
            //            polygon[triangle.A], polygon[triangle.B]);
            //        AddDetailLine(doc, view, sketchPlane,
            //            polygon[triangle.B], polygon[triangle.C]);
            //        AddDetailLine(doc, view, sketchPlane,
            //            polygon[triangle.C], polygon[triangle.A]);
            //    }

            //    foreach (int vertexIndex in guardVertices)
            //    {
            //        AddGuardMarker(
            //            doc,
            //            view,
            //            sketchPlane,
            //            polygon[vertexIndex]);
            //    }

            //    tx.Commit();
            //}

            //double areaM2 = UnitUtils.ConvertFromInternalUnits(
            //    triangulatedArea,
            //    UnitTypeId.SquareMeters);

            //TaskDialog.Show(
            //    "房间检查结果",
            //    "房间：" + room.Name + "\n" +
            //    "轮廓顶点数：" + polygon.Count + "\n" +
            //    "三角形数量：" + triangles.Count + "\n" +
            //    "三角形面积合计：" + areaM2.ToString("F3") + " m²\n" +
            //    "守卫点数量：" + guardVertices.Count);
            //////1128 HY4改后扣减
            //// 主流程：候选集只收集一次；需 using Autodesk.Revit.UI;
            //var columns = new FilteredElementCollector(doc)
            //    .OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements();
            //var beams = new FilteredElementCollector(doc)
            //    .OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements();
            //var floors = new FilteredElementCollector(doc)
            //    .OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToElements();
            //if (columns.Count == 0 || beams.Count == 0 || floors.Count == 0)
            //{
            //    TaskDialog.Show("tt", "模型中未同时检测到可扣减对象（梁、板、柱），请核查后重试。");
            //    return Result.Cancelled;
            //}

            //var beamAndFloor = beams.Concat(floors).ToList();

            //int ok = 0, fail = 0;
            //const double expand = 0.01; // ft ≈ 3mm

            //using (Transaction t = new Transaction(doc, "调整结构扣减"))
            //{
            //    t.Start();
            //    foreach (Element c in columns)
            //        foreach (Element n in GetIntersectingElements(doc, c, expand, beamAndFloor,
            //                     BuiltInCategory.OST_StructuralFraming, BuiltInCategory.OST_Floors))
            //            if (EnsureJoinOrder(doc, c, n) == 0) ok++; else fail++;

            //    doc.Regenerate(); // 阶段 1 改了几何，阶段 2 的包围盒需重算

            //    foreach (Element b in beams)
            //        foreach (Element n in GetIntersectingElements(doc, b, expand, floors,
            //                     BuiltInCategory.OST_Floors))
            //            if (EnsureJoinOrder(doc, b, n) == 0) ok++; else fail++;
            //    t.Commit();
            //}
            //TaskDialog.Show("几何连接", $"校正成功 {ok} 对，失败/跳过 {fail} 对（详见调试输出）");
            ////例程结束
            //// 0404 升级柱切板和梁，梁切板。使用 BuiltInCategory 枚举 
            //var structuralColumns = new FilteredElementCollector(doc)
            //    .OfCategory(BuiltInCategory.OST_StructuralColumns)
            //    .WhereElementIsNotElementType().ToElements();
            //var structuralFraming = new FilteredElementCollector(doc)
            //    .OfCategory(BuiltInCategory.OST_StructuralFraming)
            //    .WhereElementIsNotElementType().ToElements();
            //using (Transaction transaction = new Transaction(doc, "自动调整几何连接关系"))
            //{
            //    transaction.Start();
            //    // 1. 柱切割梁和楼板
            //    foreach (Element column in structuralColumns)
            //    {
            //        List<Element> nearbyElements = GetIntersectingElements(doc, column, 0.1); // 稍微扩大搜索范围
            //        foreach (Element nearbyElem in nearbyElements)
            //        {
            //            // 使用类型安全的比较
            //            var categoryId = nearbyElem.Category.Id.IntegerValue;
            //            if (categoryId == (int)BuiltInCategory.OST_StructuralFraming || categoryId == (int)BuiltInCategory.OST_Floors)
            //            {
            //                EnsureJoinOrder(doc, column, nearbyElem);
            //            }
            //        }
            //    }
            //    // 2. 梁切割楼板
            //    foreach (Element beam in structuralFraming)
            //    {
            //        List<Element> nearbyElements = GetIntersectingElements(doc, beam, 0.1); // 稍微扩大搜索范围
            //        foreach (Element nearbyElem in nearbyElements)
            //        {
            //            if (nearbyElem.Category.Id.IntegerValue == (int)BuiltInCategory.OST_Floors)
            //            {
            //                EnsureJoinOrder(doc, beam, nearbyElem);
            //            }
            //        }
            //    }
            //    transaction.Commit();
            //}
            ////例程结束
            //////0811 射线360扫射检测碰撞.OK
            //try
            //{
            //    // 获取用户选择的点作为射线起点
            //    XYZ origin = uiDoc.Selection.PickPoint("请选择射线起点");
            //    double deltaHeight = 200;
            //    HashSet<ElementId> hitElementIds = new HashSet<ElementId>();
            //    StringBuilder stringBuilder = new StringBuilder();
            //    // 5. 在XY平面进行360度检测（每1度一次）
            //    for (int angle = 0; angle < 360; angle++)
            //    {
            //        // 计算当前角度方向向量（Z=0）
            //        double radians = angle * Math.PI / 180;
            //        XYZ direction = new XYZ(Math.Cos(radians), Math.Sin(radians), 0);
            //        // 执行射线检测
            //        ElementId hitElementId = RaycastNearest(doc, origin, direction, deltaHeight);
            //        if (hitElementId != ElementId.InvalidElementId)
            //        {
            //            hitElementIds.Add(hitElementId);
            //        }
            //    }
            //    foreach (var item in hitElementIds)
            //    {
            //        stringBuilder.AppendLine(item.ToString());
            //    }
            //    if (hitElementIds == null) { TaskDialog.Show("结果", "没有检测到碰撞对象"); }
            //    else
            //    {
            //        TaskDialog.Show("结果", $"检测到碰撞对象: {hitElementIds.Count}\n" + $"ID: {stringBuilder.ToString()}");
            //        // 高亮显示碰撞到的图元
            //        uiDoc.Selection.SetElementIds(hitElementIds);
            //    }
            //    return Result.Succeeded;
            //}
            //catch (Exception ex)
            //{
            //    TaskDialog.Show("tt", ex.Message.ToString());
            //    return Result.Failed;
            //}
            ////例程结束
            ////0811 二维射线法手搓尝试，单点单方向碰撞.OK
            //try
            //{
            //    // 获取用户选择的点作为射线起点
            //    XYZ origin = uiDoc.Selection.PickPoint("请选择射线起点");
            //    // 定义射线方向（这里使用X轴方向）
            //    XYZ direction = XYZ.BasisX;
            //    double deltaHeight = 200;
            //    // 执行射线检测
            //    ElementId hitElementId = RaycastNearest(doc, origin, direction, deltaHeight);
            //    if (hitElementId == ElementId.InvalidElementId)
            //    {
            //        TaskDialog.Show("结果", "没有检测到碰撞对象");
            //    }
            //    else
            //    {
            //        Element hitElement = doc.GetElement(hitElementId);
            //        TaskDialog.Show("结果", $"检测到碰撞对象: {hitElement.Name}\n" + $"ID: {hitElementId.IntegerValue}");
            //        // 高亮显示碰撞到的图元
            //        uiDoc.Selection.SetElementIds(new List<ElementId> { hitElementId });
            //    }
            //    return Result.Succeeded;
            //}
            //catch (Exception ex)
            //{
            //    TaskDialog.Show("tt", ex.Message.ToString());
            //    return Result.Failed;
            //}
            ////例程结束
            //////1003 升级二维射线检测方法
            //try
            //{
            //    // 1. 获取用户选择的点作为射线起点
            //    XYZ origin = uiDoc.Selection.PickPoint("请选择扫描中心点");
            //    // 2. 定义扫描高度 (例如 200mm)
            //    double deltaHeightMM = 200.0;
            //    double heightOffset = UnitUtils.ConvertToInternalUnits(deltaHeightMM, UnitTypeId.Millimeters);
            //    XYZ scanOrigin = origin + new XYZ(0, 0, heightOffset);
            //    // 3. 准备结果容器和字符串构建器
            //    HashSet<ElementId> hitElementIds = new HashSet<ElementId>();
            //    StringBuilder stringBuilder = new StringBuilder();
            //    // 4. (性能优化) 在循环外创建 ReferenceIntersector
            //    View3D view3D = FindBest3DView(doc);
            //    if (view3D == null)
            //    {
            //        message = "项目中找不到可用于检测的3D视图。";
            //        return Result.Failed;
            //    }
            //    ReferenceIntersector intersector = new ReferenceIntersector(view3D);
            //    intersector.TargetType = FindReferenceTarget.Face;
            //    intersector.FindReferencesInRevitLinks = true;
            //    // 5. 在XY平面进行360度检测
            //    for (int angle = 0; angle < 360; angle++)
            //    {
            //        double radians = angle * Math.PI / 180.0;
            //        XYZ direction = new XYZ(Math.Cos(radians), Math.Sin(radians), 0);
            //        // 执行射线检测
            //        ReferenceWithContext refWithContext = intersector.FindNearest(scanOrigin, direction);
            //        if (refWithContext != null)
            //        {
            //            Reference reference = refWithContext.GetReference();
            //            if (reference != null && reference.ElementId != ElementId.InvalidElementId)
            //            {
            //                hitElementIds.Add(reference.ElementId);
            //            }
            //        }
            //    }
            //    // 6. 处理并显示结果
            //    if (hitElementIds.Count == 0)
            //    {
            //        TaskDialog.Show("扫描结果", "在指定高度和范围内没有检测到任何对象。");
            //    }
            //    else
            //    {
            //        foreach (var id in hitElementIds)
            //        {
            //            Element elem = doc.GetElement(id);
            //            stringBuilder.AppendLine($"ID: {id.IntegerValue}, 名称: {elem?.Name ?? "N/A"}");
            //        }
            //        TaskDialog.Show("扫描结果", $"共检测到 {hitElementIds.Count} 个独立对象:{stringBuilder}");
            //        // 高亮显示碰撞到的图元
            //        uiDoc.Selection.SetElementIds(hitElementIds.ToList());
            //        uiDoc.RefreshActiveView();
            //    }
            //    return Result.Succeeded;
            //}
            //catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            //{
            //    // 用户按 ESC 取消，是正常操作
            //    return Result.Cancelled;
            //}
            //catch (Exception ex)
            //{
            //    // 其他意外错误
            //    message = ex.Message;
            //    return Result.Failed;
            //}
            ////例程结束


            //        //////0507 官方代码测试
            //        //UIAPI详细说明，新增选项等
            //        //https://www.mxbim.com/article/detail/UIAPI.html
            //        //OptionsDialog 4个userControl待测试用途能否扩展

            //        //Truss 创建桁架并修改其桁架成员和剖面。将近1500行待深化  带界面
            //        //Site 比较旧的做法，现在是否还有看的需要？
            //        //包括TopographySurface和SiteSubRegion编辑工具，其中包括添加预定义点区域、更改点高程、移动点和删除点。
            //        //· Application.cs - 实现Revit插件接口IExternalApplication
            //        //· SiteAddRetainingPondCommand.cs - 添加一个新的圆形蓄水池到用户选择的TopographySurface的命令。
            //        //· SiteDeleteRegionAndPointsCommand.cs - 删除一个子区域和其中包含的所有地形表面点的命令。
            //        //· SiteLowerTerrainInRegionCommand.cs - 将一个子区域中包含的所有点下降3英尺的命令。
            //        //· SiteMoveRegionAndPointsCommand.cs - 将子区域及其包含的点移动到宿主表面上新的位置的命令。
            //        //· SiteNormalizeTerrainInRegionCommand.cs - 将区域中的所有点正常化到平均海拔高度的命令。
            //        //· SiteRaiseTerrainInRegionCommand.cs - 提起子区域中包含的所有点3英尺的命令。
            //        //· SiteEditingUtils.cs - 用于现场编辑命令的数据库级别工具。
            //        //· SiteUIUtils.cs - 用于现场编辑命令的用户界面工具。
            //        //StairsAutomation 基于预定义的规则和参数，创建一系列楼梯、楼梯跑和楼梯平台配置。 类目太多将近1500行待深化 无界面是否增加
            //        //· Command.cs - 包含继承自IExternalCommand接口并实现Execute方法的Command类。
            //        //· StairsAutomationUtility.cs - 掌管自动楼梯元素创建的主要类。
            //        //· IStairsConfiguration.cs - 此接口表示要创建的楼梯跑和平台的配置。
            //        //· StairsConfiguration.cs - IStairsConfiguration的特定实现，包含一些默认存储。
            //        //· StairsSingleStraightRun.cs - 表示一个单直线跑的楼梯配置。
            //        //· StairsSingleCurvedRun.cs - 由一条弯曲的楼梯跑组成的楼梯构件。
            //        //· StairsSingleSketchedStraightRun.cs - 由一个单线段直线跑组成的楼梯跑。
            //        //· StairsSingleSketchedCurvedRun.cs - 代表一个弧形跑（在Revit中将被作为绘制的跑形成）的楼梯配置。
            //        //· StairsStandardConfiguration.cs - 表示由直线跑和矩形平台组成的楼梯配置。根据输入参数切换跑。平台宽度可以独立调整。
            //        //· GeometryUtils.cs - 此示例中使用的几何实用程序。
            //        //· RunComponents / IStairsRunComponent.cs - 单个楼梯跑的基本接口。
            //        //· RunComponents / TransformedStairsComponent.cs - 一个可通过平移和旋转移动的楼梯组件的抽象基类。
            //        //· RunComponents / StraightStairsRunComponent.cs - 由线性直线跑组成的楼梯跑。
            //        //· RunComponents / CurvedStairsRunComponent.cs - 由一条弯曲的楼梯跑构成的楼梯组件。
            //        //· RunComponents / SketchedStraightStairsRunComponent.cs - 由单线段直线跑组成的楼梯跑。
            //        //· RunComponents / SketchedCurvedStairsRunComponent.cs - 由一个弧形跑组成的楼梯跑。
            //        //· LandingComponents / IStairsLandingComponent.cs - 表示平台的接口。
            //        //· LandingComponents / StairsRectangleLandingConfiguration.cs - 用于创建具有固定横截面的平台的配置。
            //        //· LandingComponents / LandingComponentUtils.cs - 处理平台时使用的实用程序。

            //        //WinderStairs 转角楼梯设计 类目太多将近1500行待深化 带界面

            //        //////0506 官方代码测试
            //        //Viewers 基于VB开发的四个工具似乎无特殊性，暂跳过

            //        ////TypeSelector 元素类型切换工具，主要功能包括：
            //        ////选择元素：用户选择一个墙体或构件（FamilyInstance）
            //        ////获取可用类型：根据选中元素显示所有可用的类型列表
            //        ////切换类型：将选中元素的类型更改为用户选择的类型
            //        ////支持类型：墙体（Wall）和构件（FamilyInstance）
            //        //try
            //        //{
            //        //    var uiDocument = commandData.Application.ActiveUIDocument;
            //        //    // 创建视图模型
            //        //    var viewModel = new TypeSelectorViewModel(uiDocument);
            //        //    // 创建并显示WPF窗口
            //        //    var window = new TypeSelectorView(viewModel);
            //        //    ////// 设置Revit为所有者窗口
            //        //    ////var revitWindow = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            //        //    ////var helper = new System.Windows.Interop.WindowInteropHelper(window)
            //        //    ////{
            //        //    ////    Owner = revitWindow
            //        //    ////};
            //        //    window.ShowDialog();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //Options 控件UserControl插件选项配置控件，主要功能包括：
            //        //按钮可用性设置：通过ComboBox控制Revit工具栏按钮在不同专业环境下的可用性
            //        //选项持久化：通过ApplicationOptions.Get()获取和应用配置
            //        //恢复默认设置：提供恢复默认配置的功能

            //        //UIAPI DragAndDrop改WPF MVVM转义测试500行不到转了近千行
            //        //家具族管理工具，主要功能包括：
            //        //显示已加载的家具族：在ListView中显示当前文档中已加载的家具族
            //        //显示可加载的族文件：在ListBox中显示可用的家具族文件
            //        //拖放功能：支持在两个列表之间拖放，实现族的加载和卸载
            //        //实时更新：拖放后自动更新Revit文档内容
            //        //try
            //        //{
            //        //    // 创建视图模型
            //        //    var viewModel = new DragAndDropViewModel(commandData.Application.ActiveUIDocument);
            //        //    // 创建并显示WPF窗口
            //        //    var window = new DragAndDropWindow(viewModel);
            //        //    //// 设置Revit为所有者窗口
            //        //    //var revitWindow = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            //        //    //var helper = new System.Windows.Interop.WindowInteropHelper(window)
            //        //    //{
            //        //    //    Owner = revitWindow
            //        //    //};
            //        //    window.ShowDialog();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //Units 单位换算部分跳过

            //        ////VersionChecking
            //        //try
            //        //{
            //        //    // 创建视图模型
            //        //    var viewModel = new VersionCheckViewModel(commandData);
            //        //    // 创建并显示WPF窗口
            //        //    var window = new VersionCheckView(viewModel);
            //        //    // 显示模态对话框
            //        //    window.ShowDialog();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = $"发生错误：{ex.Message}";
            //        //    return Result.Failed;
            //        //}

            //        ////ViewPrinter ViewSheetSetForm 初始化出错待查 其他PrintManager工具暂跳过
            //        ////Revit打印管理工具，主要功能包括：
            //        ////视图 / 图纸集管理：创建、编辑、保存、重命名、删除视图 / 图纸集
            //        ////打印范围控制：选择要打印的视图和图纸
            //        ////显示过滤：根据视图类型（仅视图 / 仅图纸 / 两者）过滤显示
            //        ////批量选择：全选 / 全不选功能
            //        //try
            //        //{
            //        //    var uiDocument = commandData?.Application?.ActiveUIDocument;
            //        //    // 创建视图模型
            //        //    var viewModel = new ViewSheetViewModel(uiDocument);
            //        //    // 创建并显示WPF窗口
            //        //    var window = new ViewSheetWindow
            //        //    {
            //        //        DataContext = viewModel
            //        //    };
            //        //    //// 设置Revit作为所有者窗口
            //        //    //var revitWindow = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            //        //    //var helper = new System.Windows.Interop.WindowInteropHelper(window)
            //        //    //{
            //        //    //    Owner = revitWindow
            //        //    //};
            //        //    var result = window.ShowDialog();
            //        //    return result == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //VisibilityControl 控制视图中的类别可见性， 已实现可跳过
            //        //显示所有类别：列出当前视图中所有可控制可见性的类别
            //        //批量控制可见性：通过复选框批量显示 / 隐藏类别
            //        //隔离元素：通过点选或框选元素，自动隔离所选元素所属的类别

            //        ////SlabProperties Revit楼板详细属性查看工具，主要功能： Slab专指基础板
            //        ////基础属性：显示楼板的标高、类型名称、跨度方向
            //        ////结构层分析：显示每个结构层的详细信息
            //        //try
            //        //{
            //        //    var service = new SlabPropertyService(commandData);
            //        //    // 检查选中的楼板
            //        //    var floor = service.GetSelectedFloor(out string error);
            //        //    if (floor == null)
            //        //    {
            //        //        message = error;
            //        //        return Result.Failed;
            //        //    }
            //        //    if (!service.IsValidFloor(floor, out error))
            //        //    {
            //        //        message = error;
            //        //        return Result.Failed;
            //        //    }
            //        //    var viewModel = new SlabPropertiesViewModel(service);
            //        //    var window = new SlabPropertiesWindow(viewModel);
            //        //    return window.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = $"发生错误: {ex.Message}";
            //        //    return Result.Failed;
            //        //}

            //        ////StructuralLayerFunction Revit楼板结构层功能查看工具，主要功能：
            //        ////选择楼板：用户选择一个楼板（Floor）
            //        ////获取复合结构：读取楼板类型的复合结构层
            //        ////提取层功能：获取每个结构层的功能（Function）
            //        ////显示结果：在对话框中按从外到内的顺序显示各层功能
            //        //try
            //        //{
            //        //    // 创建服务层
            //        //    var service = new FloorLayerService(commandData);
            //        //    // 检查是否有选中的楼板
            //        //    var floor = service.GetSelectedFloor();
            //        //    if (floor == null)
            //        //    {
            //        //        message = "请选中一个楼板";
            //        //        return Result.Failed;
            //        //    }
            //        //    // 验证楼板有效性
            //        //    if (!service.IsValidFloor(floor, out string error))
            //        //    {
            //        //        message = error;
            //        //        return Result.Failed;
            //        //    }
            //        //    // 创建视图模型并显示窗口
            //        //    var viewModel = new FloorLayerFunctionViewModel(service);
            //        //    var window = new FloorLayerFunctionView(viewModel);
            //        //    return window.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = $"发生错误: {ex.Message}";
            //        //    return Result.Failed;
            //        //}

            //        //MEPSystemTraversal 待后续增补界面和细化
            //        ////TraverseSystem  Revit MEP系统遍历分析工具，支持水暖系统分析，功能：
            //        ////系统识别：从选中的元素（机械系统、管道系统、设备、管件）中提取MEP系统
            //        ////系统遍历：沿流向遍历整个系统，构建树形结构
            //        ////数据导出：将遍历结果导出为XML文件
            //        //new MEPSystemTraversal(commandData);

            //        ////TransactionControl  Revit事务管理演示工具，主要功能：
            //        ////事务组管理：演示Transaction Group的使用
            //        ////事务管理：演示Start / Commit / Rollback操作
            //        ////墙操作：创建、移动、删除墙
            //        ////事务树显示：显示所有事务的状态 (空)
            //        //try
            //        //{
            //        //    if (commandData?.Application?.ActiveUIDocument?.Document == null)
            //        //    {
            //        //        message = "无法获取有效的Revit文档";
            //        //        return Result.Failed;
            //        //    }
            //        //    var service = new TransactionService(commandData);
            //        //    var viewModel = new TransactionViewModel(service);
            //        //    var window = new TransactionWindow(viewModel);
            //        //    return window.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////TestWallThickness Revit 墙厚度批量修改工具，主要功能
            //        ////选择墙元素 获取用户当前选择的元素
            //        ////过滤墙类型 只处理 Wall 类型的元素
            //        ////修改墙厚度 将墙的每一层厚度乘以 10 倍
            //        ////事务管理    使用 Transaction 确保修改可撤销
            //        //// 获取Revit应用程序和文档对象
            //        //UIApplication application = commandData.Application;
            //        //UIDocument document = application.ActiveUIDocument;
            //        //// 标记是否选中了墙元素
            //        //bool selectWalls = false;
            //        //// 启动事务 - 所有修改将在一个事务中完成，支持撤销
            //        //Transaction tran = new Transaction(document.Document, "测试墙厚度修改");
            //        //tran.Start();
            //        //// 遍历用户当前选中的所有元素
            //        //foreach (ElementId elementId in document.Selection.GetElementIds())
            //        //{
            //        //    // 根据ID获取元素实例
            //        //    Element element = document.Document.GetElement(elementId);
            //        //    // 检查元素是否为墙类型
            //        //    if (element is Wall)
            //        //    {
            //        //        Wall wall = (Wall)element;
            //        //        selectWalls = true;  // 标记已选中墙
            //        //        try
            //        //        {
            //        //            // 获取墙类型的复合结构（包含各层材料、厚度、功能等信息）
            //        //            CompoundStructure cs = wall.WallType.GetCompoundStructure();
            //        //            // 遍历复合结构的每一层
            //        //            for (int ii = 0; ii < cs.LayerCount; ii++)
            //        //            {
            //        //                // 获取当前层厚度并乘以10
            //        //                double currentWidth = cs.GetLayerWidth(ii);
            //        //                double newWidth = currentWidth * 10;

            //        //                // 设置新的层厚度
            //        //                cs.SetLayerWidth(ii, newWidth);
            //        //            }
            //        //            // 将修改后的复合结构应用回墙类型
            //        //            // 注意：这会修改墙类型，影响所有使用该类型的墙实例
            //        //            wall.WallType.SetCompoundStructure(cs);
            //        //            // 强制重新生成文档以更新显示
            //        //            document.Document.Regenerate();
            //        //        }
            //        //        catch (Exception ex)
            //        //        {
            //        //            // 遇到错误跳过当前墙，继续处理下一个
            //        //            // 不抛出异常，避免中断整个批处理流程
            //        //            continue;
            //        //        }
            //        //    }
            //        //}
            //        //// 根据是否选中墙决定事务提交或回滚
            //        //if (selectWalls)
            //        //{
            //        //    // 提交事务 - 保存所有修改
            //        //    tran.Commit();
            //        //    return Result.Succeeded;
            //        //}
            //        //else
            //        //{
            //        //    // 未选中任何墙，设置提示消息
            //        //    message = "请至少选择一个墙。";
            //        //    // 回滚事务 - 撤销所有修改
            //        //    tran.RollBack();
            //        //    return Result.Cancelled;
            //        //}

            //        ////TestFloorThickness Revit楼板厚度批量修改工具，主要功能：
            //        ////选择楼板：用户选择一个或多个楼板
            //        ////获取复合结构：读取楼板类型的复合结构（CompoundStructure）
            //        ////修改层厚度：将每个结构层的厚度乘以10
            //        ////应用修改：将修改后的复合结构应用回楼板类型
            //        //try
            //        //{
            //        //    // 验证命令数据
            //        //    if (commandData?.Application?.ActiveUIDocument?.Document == null)
            //        //    {
            //        //        message = "无法获取有效的Revit文档";
            //        //        return Result.Failed;
            //        //    }
            //        //    // 检查是否有选中的楼板
            //        //    var service = new FloorThicknessService(commandData);
            //        //    var floors = service.GetSelectedFloors();
            //        //    if (floors.Count == 0)
            //        //    {
            //        //        TaskDialog.Show("提示", "请至少选中一个楼板");
            //        //        return Result.Cancelled;
            //        //    }
            //        //    // 创建视图模型并显示窗口
            //        //    var viewModel = new FloorThicknessViewModel(service);
            //        //    var window = new FloorThicknessView(viewModel);
            //        //    return window.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = $"发生错误: {ex.Message}";
            //        //    return Result.Failed;
            //        //}

            //        //TagBeam Revit结构构件标注工具集，包含三个主要功能： 标注梁可用，钢筋有增补代码未测试
            //        //1.TagBeam - 梁端部标注
            //        //选中梁后，在梁的两端自动添加标记
            //        //支持多种标记类型：结构框架标记、材质标记、多类别标记
            //        //可设置标记方向、是否带引线
            //        //2.TagRebar - 钢筋标记
            //        //为选中的钢筋添加标记
            //        //在钢筋的第一个端点放置标记
            //        //3.CreateText - 创建文字注释
            //        //为选中的钢筋创建文字注释
            //        //显示钢筋的类别和名称
            //        ///// <summary>
            //        ///// 钢筋标记命令
            //        ///// </summary>
            //        //try
            //        //{
            //        //    var service = new TaggingService(commandData);
            //        //    // 检查是否有选中的钢筋
            //        //    var rebars = service.GetSelectedRebars();
            //        //    if (rebars.Count == 0)
            //        //    {
            //        //        message = "请至少选中一个钢筋";
            //        //        return Result.Failed;
            //        //    }
            //        //    var viewModel = new TagRebarViewModel(service);
            //        //    var window = new TagRebarView(viewModel);
            //        //    return window.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}
            //        ///// <summary>
            //        ///// 梁端标记命令
            //        ///// </summary>
            //        //try
            //        //{
            //        //    var service = new TaggingService(commandData);
            //        //    // 检查是否有选中的梁
            //        //    var beams = service.GetSelectedBeams();
            //        //    if (beams.Count == 0)
            //        //    {
            //        //        message = "请至少选中一个梁";
            //        //        return Result.Failed;
            //        //    }
            //        //    var viewModel = new TagBeamViewModel(service);
            //        //    var window = new TagBeamView(viewModel);
            //        //    return window.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}
            //        ///// <summary>
            //        ///// 钢筋文字注释命令（简化版，直接执行）
            //        ///// </summary>
            //        //try
            //        //{
            //        //    var service = new TaggingService(commandData);
            //        //    var rebars = service.GetSelectedRebars();
            //        //    if (rebars.Count == 0)
            //        //    {
            //        //        message = "请至少选中一个钢筋";
            //        //        return Result.Failed;
            //        //    }
            //        //    int successCount = 0;
            //        //    foreach (var rebarInfo in rebars)
            //        //    {
            //        //        if (service.CreateRebarTextNote(rebarInfo.Rebar))
            //        //            successCount++;
            //        //    }
            //        //    TaskDialog.Show("完成", $"成功创建了 {successCount} 个文字注释");
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////StructSample Revit沿墙布置结构柱工具。逻辑似无问题，柱墙均应编码，后续待研究组合 主要功能：
            //        ////选择墙：用户选择需要布置柱的墙
            //        ////过滤墙：过滤出有顶部和底部约束的有效墙
            //        ////加载柱族：查找指定的柱族类型（木柱 191x292mm）
            //        ////计算位置：根据墙的长度和间距（5英尺）计算柱的位置
            //        ////放置柱：沿墙方向等间距放置柱，包括起点和终点
            //        //new CreateColumnByWall(commandData);

            //        ////Revit点标注(SpotDimension)信息查看工具，主要功能：
            //        ////视图筛选：按视图筛选显示点标注
            //        ////点标注列表：显示选中视图中所有点标注
            //        ////参数信息展示：显示选中点标注的详细参数（包括类型参数和实例参数）
            //        ////高亮显示：选中点标注后在Revit中高亮显示
            //        //try
            //        //{
            //        //    // 创建服务层
            //        //    var service = new SpotDimensionService(commandData);
            //        //    // 创建视图模型
            //        //    var viewModel = new SpotDimensionAnalyzerViewModel(commandData, service);
            //        //    // 创建并显示窗口
            //        //    var window = new SpotDimensionAnalyzerView(viewModel);
            //        //    // 显示对话框
            //        //    bool? result = window.ShowDialog();
            //        //    return result == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = $"发生错误: {ex.Message}\n{ex.StackTrace}";
            //        //    return Result.Failed;
            //        //}

            //        ////SpanDirection Revit楼板跨度方向分析工具，基本可用。。主要功能：
            //        ////用户选择一个楼板(Slab / Floor)
            //        ////获取楼板的跨度方向角度(SpanDirectionAngle)
            //        ////获取楼板的所有跨度方向符号(SpanDirectionSymbols)
            //        ////在对话框中显示这些信息
            //        //// 初始化文档引用
            //        //try
            //        //{
            //        //    // 获取用户选中的元素ID集合
            //        //    Floor selectedFloor = doc.GetElement(uiDoc.Selection.PickObject(ObjectType.Element, new FloorSelectionFilter(), "sth")) as Floor;
            //        //    // 验证是否选中了元素
            //        //    if (selectedFloor == null)
            //        //    {
            //        //        TaskDialog.Show("tt", "请先选择一个楼板");
            //        //        return Result.Cancelled;
            //        //    }
            //        //    // 处理选中的楼板元素
            //        //    new FloorSpanDirectionProcess(selectedFloor);
            //        //}
            //        //catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            //        //{
            //        //    // 使用异常过滤器，仅捕获特定的预期异常
            //        //    message = $"操作错误: {ex.Message}";
            //        //    return Result.Failed;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = $"未预期的错误: {ex}\n{ex.StackTrace}";
            //        //    return Result.Failed;
            //        //}

            //        //SolidSolidCut 待后续研究
            //        //Cut命令：使用一个实体（球体）切割另一个实体（立方体），演示SolidSolidCutUtils.AddCutBetweenSolids API
            //        //Uncut命令：移除两个实体之间的切割关系，恢复原始形状，演示SolidSolidCutUtils.RemoveCutBetweenSolids API

            //        ////SlabShapeEditing 转义基本完整但有重复MathTool和View比较臃肿问题
            //        ////选中楼板后在WinForm窗口中显示2D轮廓
            //        ////支持添加顶点（Vertex）和折线（Crease）
            //        ////支持移动和旋转视角
            //        ////支持重置形状和更新操作
            //        //Floor selectedFloor = doc.GetElement(uiDoc.Selection.PickObject(ObjectType.Element, new FloorSelectionFilter(), "sth")) as Floor;
            //        //try
            //        //{
            //        //    // 创建服务层
            //        //    var profileService = new SlabProfileService(commandData, selectedFloor);
            //        //    // 创建ViewModel
            //        //    var viewModel = new SlabShapeEditorViewModel(profileService);
            //        //    // 创建并显示WPF窗口
            //        //    var window = new SlabShapeEditorView(viewModel);
            //        //    //window.Owner = System.Windows.Application.Current.MainWindow;
            //        //    return window.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (System.Exception ex)
            //        //{
            //        //    message = $"错误: {ex.Message}";
            //        //    return Result.Failed;
            //        //}

            //        //0505 官方代码测试
            //        ////SinePlotter 沿正弦曲线批量放置族实例，生成由族实例构成的波形图案。
            //        ////查找指定名称的族符号（FamilySymbol）
            //        ////根据分区数计算角度增量 θ = 2π / partitions
            //        ////循环计算每个点的位置(x, y)
            //        ////在计算出的位置上放置族实例
            //        //    try
            //        //    {
            //        //        //Application 为自定义，部分逻辑在那里
            //        //        var fsName = Application2.GetFamilySymbolName();
            //        //        // 查找指定名称的族符号
            //        //        var familySymbol = FindFamilySymbol(doc, fsName);
            //        //        if (familySymbol == null)
            //        //        {
            //        //            TaskDialog.Show("族符号加载错误", "项目中未加载指定的族符号。");
            //        //            return Result.Failed;
            //        //        }
            //        //        // 激活族符号
            //        //        if (!familySymbol.IsActive)
            //        //        {
            //        //            familySymbol.Activate();
            //        //        }
            //        //        // 获取绘制参数
            //        //        var plotter = new FamilyInstancePlotter(familySymbol, doc);
            //        //        var parameters = Application2.GetPlottingParameters();
            //        //        // 沿曲线放置实例
            //        //        plotter.PlaceInstancesOnCurve(
            //        //            parameters.partitions,
            //        //            parameters.period,
            //        //            parameters.amplitude,
            //        //            parameters.numOfCircles);
            //        //        return Result.Succeeded;
            //        //    }
            //        //    catch (Exception ex)
            //        //    {
            //        //        message = ex.Message;
            //        //        return Result.Failed;
            //        //    }
            //        ///// <summary>
            //        ///// 查找族符号 - 使用LINQ和模式匹配
            //        ///// </summary>
            //        //private static FamilySymbol FindFamilySymbol(Document doc, string symbolName)
            //        //{
            //        //    var collector = new FilteredElementCollector(doc);
            //        //    return collector.OfClass(typeof(FamilySymbol))
            //        //        .Cast<FamilySymbol>()
            //        //        .FirstOrDefault(s => s.Name == symbolName);
            //        //}

            //        ////SharedCoordinateSystem Revit 共享坐标系统示例程序的功能 跟预想差异较大 没啥深究必要 界面可看一下
            //        ////CoordinateSystemData 数据层 -管理项目位置、偏移量、经纬度等核心数据
            //        ////CoordinateSystemDataForm    表现层(WinForms) - 位置列表、偏移量编辑、城市选择、时区设置
            //        ////DuplicateForm   复制位置对话框（未提供代码）
            //        //try
            //        //{
            //        //    CoordinateSystemView window = new CoordinateSystemView(commandData);
            //        //    // 使用ShowDialog模态显示，确保Revit事务正确管理
            //        //    bool? result = window.ShowDialog();
            //        //    if (result == true)
            //        //    {
            //        //        return Result.Succeeded;
            //        //    }
            //        //    else
            //        //    {
            //        //        return Result.Cancelled;
            //        //    }
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //////ShaftHolePuncher 在墙、楼板、梁或自由空间中创建竖井洞口（Shaft Opening），用户可以在2D预览区域绘制任意形状的曲线。
            //        //////几何部分命令与已有重复ITool，RectangleTool、LineTool、MathTools等，代码量太长只有核心逻辑缺失太多
            //        //////Revit 3D世界坐标
            //        //////↓ To2DMatrix（投影到平面）
            //        //////↓ MoveToCenterMatrix（居中）
            //        //////↓ ScaleMatrix（缩放适配PictureBox）
            //        //////↓ TransformPoints（屏幕坐标偏移）
            //        //////→ 2D屏幕坐标
            //        ////var selectedIds = uiDoc.Selection.GetElementIds();
            //        ////Profile3 profile;
            //        ////if (selectedIds.Count == 0)
            //        ////{
            //        ////    profile = new ProfileNull(commandData);
            //        ////}
            //        ////else if (selectedIds.Count == 1)
            //        ////{
            //        ////    var element = uiDoc.Document.GetElement(selectedIds.First());
            //        ////    if (element is Wall)
            //        ////    {
            //        ////        var wall = (Wall)element;
            //        ////        profile = new ProfileWall(wall, commandData);
            //        ////    }
            //        ////    else if (element is Floor)
            //        ////    {
            //        ////        var floor = (Floor)element;
            //        ////        profile = new ProfileFloor(floor, commandData);
            //        ////    }
            //        ////    else if (element is FamilyInstance)
            //        ////    {
            //        ////        var fi = (FamilyInstance)element;
            //        ////        if (fi.StructuralType == Structure.StructuralType.Beam)
            //        ////        {
            //        ////            profile = new ProfileBeam(fi, commandData);
            //        ////        }
            //        ////        else
            //        ////        {
            //        ////            throw new Exception("请选择一个墙、楼板或梁来创建洞口，或取消选择以创建自由竖井洞口。");
            //        ////        }
            //        ////    }
            //        ////    else
            //        ////    {
            //        ////        throw new Exception("请选择一个墙、楼板或梁来创建洞口，或取消选择以创建自由竖井洞口。");
            //        ////    }
            //        ////}
            //        ////else
            //        ////{
            //        ////    message = "请仅选择一个元素，或取消选择以创建自由竖井洞口。";
            //        ////    return Result.Failed;
            //        ////}
            //        ////var viewModel = new ShaftHolePuncherViewModel(profile, commandData);
            //        //var viewModel = new ShaftHolePuncherViewModel(new ProfileNull(commandData), commandData);
            //        //var window = new ShaftHolePuncherView { DataContext = viewModel };
            //        //viewModel.CloseWindow = window.Close;
            //        //window.ShowDialog();


            //        ////Selections 似乎也有VB版 多种图形交互选择功能，包括元素选择、面选择、点选择、移动元素、放置窗体和创建圆形等。
            //        ////整体逻辑有问题，几个执行命令是独立的没有放到VM中。
            //        ////PickforDeletion 多选元素并删除
            //        ////PlaceAtPointOnWallFace 在墙面点上放置固定尺寸窗户
            //        ////PlaceAtPickedFaceWorkplane 选择平面→设工作平面→拾取圆心→画圆
            //        ////SelectionDialog 拾取元素→拾取点→移动元素到点
            //        //try
            //        //{
            //        //    var viewModel = new SelectionDialogViewModel(commandData);
            //        //    var window = new SelectionDialogView { DataContext = viewModel };
            //        //    viewModel.CloseWindow = window.Close;
            //        //    window.ShowDialog();

            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////ScheduleToHTML 将当前活动的明细表（Schedule）导出为HTML文件，支持单元格合并、背景色、字体样式等格式保留。
            //        ////TableSectionData 获取明细表的分区数据（表头 / 主体）
            //        ////HtmlTextWriter.NET HTML写入器，简化标签生成
            //        ////合并单元格处理 通过TableMergedCell获取合并范围，设置colspan / rowspan
            //        ////写html部分需要引用using System.Web.UI; 可能有nuget引入库问题
            //        //if (!(activeView is ViewSchedule schedule))
            //        //{
            //        //    TaskDialog.Show("无法继续", "活动视图必须是明细表。");
            //        //    return Result.Cancelled;
            //        //}
            //        //var exporter = new ScheduleHtmlExporter(schedule);
            //        //exporter.ExportToHtml();

            //        ////ScheduleCreation 自动创建墙体明细表并添加到图纸，同时对明细表进行格式化和过滤设置。
            //        ////ScheduleCreationUtility	明细表创建工具类，封装创建、格式化、添加到图纸的逻辑
            //        ////new ScheduleCreatorCommand(commandData);
            //        //try
            //        //{
            //        //    var utility = new ScheduleCreatorCommand(commandData);
            //        //    utility.CreateAndAddSchedules(uiDoc);
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////ScheduleAutomaticFormatter 自动格式化明细表（Schedule）的列背景色，并在明细表变化时自动更新格式。
            //        ////ScheduleFormatterCommand 外部命令，对选中的明细表应用格式并注册更新器
            //        ////ScheduleFormatter   格式化器，实现IUpdater接口，监听明细表变化
            //        ////用户选择明细表 → 执行命令..应用格式：为明细表列设置交替背景色..添加标记：使用ExtensibleStorage在明细表上添加"Formatted"标记..注册更新器：监听所有带标记的明细表，变化时自动重新格式化
            //        //new ScheduleFormatterCommand(commandData);

            //        //RvtSamples 示例项数据模型类，用于存储Revit插件菜单中每个示例项的配置信息。作为数据容器，存储一个菜单项的完整配置信息，供Ribbon菜单生成时使用。

            //        ////RoutingPreferenceAnalysis 分析管道的路由偏好设置，检查管段（Segments）和管件（Fittings）的配置问题，并以XML格式输出结果。 Builder近千行，后面几个命令相对独立没有从窗体调用
            //        ////WPF窗口，提供管道类型选择、尺寸选择、分析功能
            //        ////Analyzer    分析器（未完整显示），检查路由偏好规则
            //        ////PartIdInfo  存储管段 / 管件的ID和分组类型信息
            //        ////Validation 验证辅助类（未完整显示），检查MEP模块和管道定义
            //        ////FindFolderUtility	查找Revit安装目录中的族文件，支持用户自定义路径
            //        ////RoutingPreferenceDataException 自定义异常类
            //        ////SchemaValidationHelper 验证XML文档是否符合预定义的XSD架构
            //        ////CommandReadPreferences 从XML文件读取路由偏好配置数据，并在文档中创建管道类型、管段、尺寸和路由偏好规则。
            //        ////CommandWritePreferences  将当前文档中的路由偏好配置导出为XML文件，供CommandReadPreferences命令后续导入使用。
            //        ////RoutingPreferenceBuilder 从XML读取路由偏好配置并在Revit中创建完整的管道系统，以及将现有管道配置导出为XML。主要功能： 从 XML 导入管道系统配置 - 读取 XML 文件，创建 / 加载管道族、管段、管径、管件、路由偏好规则..导出管道系统配置到 XML - 将当前文档中的管道配置序列化为 XML..管理管道系统的各种类型 - 管段(Segment)、管件(Fitting)、材质(Material)、管程类型(Schedule)、管类型(PipeType)..路由偏好管理 - 控制管道自动布线时优先使用的管件类型（弯头、三通、变径等）
            //        //// 验证管道定义
            //        //if (!new FilteredElementCollector(doc).OfClass(typeof(PipeType)).Any())
            //        //{
            //        //    TaskDialog.Show("路由偏好分析", "文档中没有定义管道类型。");
            //        //    return Result.Cancelled;
            //        //}
            //        //var viewModel = new RoutingPreferenceViewModel(commandData.Application);
            //        //var window = new RoutingPreferenceView { DataContext = viewModel };
            //        //viewModel.CloseWindow = window.Close;
            //        //window.ShowDialog();

            //        ////RotateFramingObjects 旋转选中的结构构件（梁、支撑、柱），支持绝对旋转和相对旋转两种模式。
            //        //// 验证选中元素
            //        //var selectedIds = uiApp.ActiveUIDocument.Selection.GetElementIds();
            //        //if (selectedIds.Count == 0)
            //        //{
            //        //    message = "请选中需要旋转的梁、支撑或柱。";
            //        //    return Result.Failed;
            //        //}
            //        ////// 验证选中元素是否为有效的结构构件
            //        ////var invalidElements = selectedIds
            //        ////    .Select(id => doc.GetElement(id))
            //        ////    .Where(e => !IsValidStructuralElement(e))
            //        ////    .ToList();
            //        ////if (invalidElements.Any())
            //        ////{
            //        ////    message = "选中的元素中包含非梁/支撑/柱的构件。";
            //        ////    foreach (var elem in invalidElements)
            //        ////        elements.Insert(elem);
            //        ////    return Result.Failed;
            //        ////}
            //        ////    /// <summary>
            //        ////    /// 判断是否为有效的结构构件
            //        ////    /// </summary>
            //        ////private static bool IsValidStructuralElement(Element element)
            //        ////{
            //        ////    return element is FamilyInstance instance &&
            //        ////           (instance.StructuralType == StructuralType.Beam ||
            //        ////            instance.StructuralType == StructuralType.Brace ||
            //        ////            instance.StructuralType == StructuralType.Column);
            //        ////}
            //        //// 显示旋转对话框
            //        //var viewModel = new RotateFramingViewModel(uiApp);
            //        //var window = new RotateFramingView { DataContext = viewModel };
            //        //viewModel.CloseWindow = window.Close;
            //        ////// 如果是单个梁/支撑，尝试获取当前旋转值并填入
            //        ////if (selectedIds.Count == 1)
            //        ////{
            //        ////    var element = doc.GetElement(selectedIds.First());
            //        ////    if (element is FamilyInstance instance)
            //        ////    {
            //        ////        var currentAngle = GetCurrentRotationAngle(instance);
            //        ////        if (currentAngle.HasValue)
            //        ////            viewModel.RotationAngle = currentAngle.Value;
            //        ////    }
            //        ////}
            //        ////    /// <summary>
            //        ////    /// 获取构件当前的旋转角度（度数）
            //        ////    /// </summary>
            //        ////private static double? GetCurrentRotationAngle(FamilyInstance instance)
            //        ////{
            //        ////    const string paramName = "Cross-Section Rotation";
            //        ////    if (instance.StructuralType == StructuralType.Beam ||
            //        ////        instance.StructuralType == StructuralType.Brace)
            //        ////    {
            //        ////        var param = instance.LookupParameter(paramName);
            //        ////        if (param != null && param.StorageType == StorageType.Double)
            //        ////        {
            //        ////            return Math.Round(param.AsDouble() * 180 / Math.PI, 3);
            //        ////        }
            //        ////    }
            //        ////    else if (instance.StructuralType == StructuralType.Column)
            //        ////    {
            //        ////        var location = instance.Location as LocationPoint;
            //        ////        if (location != null)
            //        ////        {
            //        ////            return Math.Round(location.Rotation * 180 / Math.PI, 3);
            //        ////        }
            //        ////    }
            //        ////    return null;
            //        ////}
            //        //window.ShowDialog();

            //        ////RoomSchedule 从Excel文件导入房间数据并在Revit中创建房间，支持房间数据的双向同步。
            //        ////RoomScheduleForm WinForm窗体，显示Excel数据源和Revit房间列表
            //        ////RoomsData 改分布类  Revit房间数据管理类，获取房间参数、判断共享参数
            //        ////XlsDBConnector  Excel数据源连接器，读取 / 更新.xls文件
            //        //try
            //        //{
            //        //    using (var transaction = new Transaction(commandData.Application.ActiveUIDocument.Document, "房间调度"))
            //        //    {
            //        //        transaction.Start();

            //        //        var viewModel = new RoomScheduleViewModel(commandData);
            //        //        var window = new RoomScheduleView { DataContext = viewModel };
            //        //        viewModel.CloseWindow = window.Close;
            //        //        window.ShowDialog();

            //        //        transaction.Commit();
            //        //    }
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //////Rooms 房间管理实现，包括房间标记、编号排序、部门面积统计和导出功能。基本可用
            //        //////RoomsData 核心数据类，管理房间数据、标记、部门统计
            //        //////roomsInformationForm    WinForm窗体，显示房间列表和部门信息
            //        //try
            //        //{
            //        //    using (var transaction = new Transaction(commandData.Application.ActiveUIDocument.Document, "房间管理"))
            //        //    {
            //        //        transaction.Start();
            //        //        var viewModel = new RoomManagerOffViewModel(commandData);
            //        //        var window = new RoomManagerOffView { DataContext = viewModel };
            //        //        viewModel.CloseWindow = window.Close;
            //        //        window.ShowDialog();
            //        //        transaction.Commit();
            //        //    }
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////RoofsRooms RoomRoofBoundaryChecker检查房间与屋顶的几何关系，判断哪些房间有边界屋顶，哪些房间缺少边界屋顶。 逻辑似乎有问题 待修复
            //        ////获取所有房间 / 空间   从文档中获取所有Room和Space元素
            //        ////计算房间几何  使用SpatialElementGeometryCalculator计算房间的几何体
            //        ////分析边界子面  检查房间每个面的边界子面，判断是否与屋顶相交
            //        ////分类记录    将有屋顶和无屋顶的房间分别记录
            //        ////输出结果    将结果写入日志文件并显示在TaskDialog中
            //        //new RoomRoofBoundaryChecker(commandData, elements);

            //        //Ribbon创建自定义Ribbon选项卡和面板，提供创建墙体的各种UI控件。 可跳过

            //        //LibraryPath 管理Revit的库路径（Library Paths）设置。应该是API已过期但不报错
            //        //LoadFamily 加载族文件（Family）和族类型（Family Symbol）。获取Revit的库路径配置，递归搜索族文件
            //        //RvtUtils 静态方法用于提取和显示元素的信息，包括参数、几何体和位置。报告属性参数和几何体信息，MsgBox对话框
            //        //Selection 获取当前选中的元素并显示其基本信息。基本信息较简单 跳过
            //        ////ShowElementData VB转C# 显示选中元素的详细信息，包括类型、位置、几何体和参数。
            //        //// 获取选中的元素
            //        //var selectedElements = GetSelectedElements(doc, uiDoc.Selection.GetElementIds());
            //        //// 显示选中数量
            //        //ShowMessage($"选中元素数量: {selectedElements.Count}");
            //        //// 遍历每个选中元素
            //        //foreach (var element in selectedElements)
            //        //{
            //        //    ShowElementType(element);
            //        //    ShowElementLocation(element);
            //        //    ShowElementGeometry(uiApp.Application, element);
            //        //    ShowElementParameters(element);
            //        //    ShowSeparator();
            //        //}

            //        //Reinforcement 快速为混凝土结构梁/柱添加配筋 跳过 有的几何方法需要和已转移的Reinforcement相关类对比

            //        ////ReferencePlane 参照平面管理 难得基本可用
            //        ////在选中的墙或楼板上创建参考平面（Reference Plane），并提供现有参考平面的列表查看功能。
            //        ////参考平面列表显示：在DataGridView中显示文档中所有参考平面的ID、端点、法线信息
            //        //var viewModel = new ReferencePlaneMgrViewModel(uiDoc);
            //        //var window = new ReferencePlaneMgrView { DataContext = viewModel };
            //        //viewModel.CloseWindow = window.Close;
            //        //window.ShowDialog();

            //        //RebarContainerAnyShapeType 为选中的混凝土梁或柱自动创建钢筋（Rebar）。跳过
            //        //FrameReinMakerFactory 工厂类，根据选中元素类型创建对应的钢筋生成器
            //        //FrameReinMaker  钢筋生成器基类 / 接口，具体实现梁 / 柱的钢筋创建逻辑

            //        ////ReadonlySharedParameters 只读共享参数 管理只读共享参数，支持批量设置参数值并将参数绑定到文档。
            //        ////有多个入口方法类，尝试增加WPF窗口统一进入
            //        ////SetReadonlyCost1 / 2  设置"ReadonlyCost"参数（基于ID / 增量计算）
            //        ////SetReadonlyId1 / 2    设置"ReadonlyId"参数（基于UniqueId / 类型名 + ID）
            //        ////BindNewReadonlySharedParametersToDocument 创建并绑定两个只读共享参数到文档
            //        ////ReadonlyCostSetter 成本参数设置逻辑
            //        ////ReadonlyIdSetter ID参数设置逻辑
            //        ////SharedParameterBindingManager 共享参数绑定管理器（定义、类别、绑定）
            //        //var viewModel = new ReadonlySharedParametersViewModel(doc);
            //        //var window = new ReadonlySharedParametersView { DataContext = viewModel };
            //        //viewModel.CloseWindow = window.Close;
            //        //window.ShowDialog();

            //        ////ProjectInfo 查看和编辑项目信息（Project Information），并提供了丰富的gbXML导出相关配置数据。
            //        ////ProjectInfoWrapper	项目信息的PropertyGrid包装类 还有一堆专用的converter
            //        ////原先的一些项目属性被移除了，wpf莫名增加了一种propGrid控件，没啥必要深究这部分
            //        //// 初始化全局信息
            //        ////RevitStartInfo.RevitApp = commandData.Application.Application;
            //        //RevitStartInfo.RevitDoc = doc;
            //        //RevitStartInfo.RevitProduct = commandData.Application.Application.Product;
            //        //var viewModel = new ProjectInfoViewModel(doc);
            //        //var window = new ProjectInfoView{ DataContext = viewModel };
            //        //bool? shouldSave = null;
            //        ////viewModel.CloseRequested = save =>
            //        ////{
            //        ////    shouldSave = save;
            //        ////    window.Close();
            //        ////};
            //        //window.ShowDialog();
            //        //if (shouldSave == true)
            //        //{
            //        //    using (var transaction = new Transaction(doc, "更新项目信息"))
            //        //    {
            //        //        transaction.Start();
            //        //        transaction.Commit();
            //        //    }
            //        //    return Result.Succeeded;
            //        //}

            //        //PowerCircuit 电气电路插件的核心数据类，负责：
            //        //收集连接器信息：验证选中设备是否有可用的电气连接器
            //        //收集电路信息：找出所有选中设备共用的电路
            //        //执行操作：创建电路、编辑电路、选择 / 断开配电盘
            //        //结构有点复杂，但ElectricalSystemSet在2021版已被废掉，还有无必要深入
            //        //try
            //        //{
            //        //    // 验证是否有选中的元素
            //        //    var selectedIds = commandData.Application.ActiveUIDocument.Selection.GetElementIds();
            //        //    if (selectedIds.Count == 0)
            //        //    {
            //        //        message = "请选中需要操作的电气设备（如灯具）。";
            //        //        return Result.Failed;
            //        //    }
            //        //    // 创建操作数据对象
            //        //    var operationData = new CircuitOperationData(commandData);
            //        //    // 显示主操作窗口
            //        //    var mainVm = new CircuitOperationViewModel(operationData);
            //        //    OfficalSamples.OperationType? selectedOperation = null;
            //        //    mainVm.OperationSelected += op => selectedOperation = op;
            //        //    var mainWindow = new CircuitOperationView { DataContext = mainVm };
            //        //    mainVm.CloseWindow = () => mainWindow.Close();
            //        //    mainWindow.ShowDialog();
            //        //    if (!selectedOperation.HasValue) return Result.Cancelled;
            //        //    // 处理编辑电路子操作
            //        //    if (selectedOperation == OfficalSamples.OperationType.EditCircuit)
            //        //    {
            //        //        // 如果有多个电路，已在主VM中处理选择
            //        //        var editVm = new EditCircuitViewModel();
            //        //        EditOptionType? editOption = null;
            //        //        editVm.EditOptionConfirmed += opt => editOption = opt;
            //        //        var editWindow = new CircuitEditWindow { DataContext = editVm };
            //        //        editVm.CloseWindow = () => editWindow.Close();
            //        //        editWindow.ShowDialog();
            //        //        if (editOption.HasValue)
            //        //        {
            //        //            operationData.EditOption = editOption.Value;
            //        //        }
            //        //        else
            //        //        {
            //        //            return Result.Cancelled;
            //        //        }
            //        //    }
            //        //    // 执行操作
            //        //    operationData.Operation = selectedOperation.Value;
            //        //    operationData.Operate();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.ToString();
            //        //    return Result.Failed;
            //        //}

            //        //////0505 官方代码测试
            //        //PostCommandWorkflow监控文档保存操作，在保存前检查是否已添加修订（Revision），并引导用户完成修订流程。
            //        //目前执行缺乏反馈，待重修
            //        //PostCommandRevisionMonitor 核心监控类，订阅DocumentSaving事件，处理修订检查逻辑
            //        //PostCommandRevisionMonitorEvent 外部事件处理器，在修订命令完成后执行清理和重新保存
            //        //new PostCommandRevisionMonitor(doc);

            //        //PointCloudEngine 点云相关跳过

            //        ////PlacementOptions 帮助用户放置族实例，支持两种放置方式：  
            //        ///////原逻辑 两重界面就没有必要 待重优化
            //        ////FaceBased(基于面) 将族实例放置在现有面上 插座、开关、设备
            //        ////SketchBased(基于草图)  通过绘制草图线放置族实例 梁、支撑、幕墙网格
            //        //try
            //        //{
            //        //    if (commandData.Application.ActiveUIDocument?.Document == null)
            //        //    {
            //        //        message = "请打开一个活动文档。";
            //        //        return Result.Failed;
            //        //    }
            //        //    var window = new FamilyPlacementView(commandData);
            //        //    window.ShowDialog();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////PhysicalProp
            //        ////读取并显示结构构件（梁、柱、支撑）的材料物理属性。使用TaskDialog显示所有属性值.
            //        //new DumpMaterialPhysicalParameters(commandData);

            //        ////PlaceFamilyInstanceByFace 在选中的面上创建基于点(Point-Based)或基于线(Line-Based)的族实例
            //        ////原逻辑 两重界面就没有必要 待重优化
            //        ////BasedTypeForm 选择族类型（Point - Based / Line - Based）
            //        ////PlaceFamilyInstanceForm 主窗体，选择面、族类型、位置和方向
            //        ////FamilyInstanceCreator   核心数据类，管理面列表、族符号列表，执行创建
            //        ////BasedType   枚举类型（Point / Line）
            //        //try
            //        //{
            //        //    var creator = new FamilyInstanceCreator(commandData.Application);
            //        //    var baseTypeWindow = new PlaceFamilyBasedTypeView();
            //        //    var baseTypeVm = new BasedTypeViewModel();
            //        //    baseTypeWindow.DataContext = baseTypeVm;
            //        //    BasedType? selectedType = null;
            //        //    baseTypeVm.TypeSelected += type => selectedType = type;
            //        //    baseTypeVm.CloseWindow = () => baseTypeWindow.Close();
            //        //    baseTypeWindow.ShowDialog();
            //        //    if (selectedType.HasValue)
            //        //    {
            //        //        var placeWindow = new PlaceFamilyInstanceView(creator, selectedType.Value);
            //        //        placeWindow.ShowDialog();
            //        //    }
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////PhaseSample PickPhaseCmd根据构件的创建阶段或拆除阶段来筛选和选择构件。
            //        //var document = commandData.Application.ActiveUIDocument.Document;
            //        //// 检查是否有阶段定义
            //        //if (document.Phases.Size == 0)
            //        //{
            //        //    message = "当前文档中没有定义任何阶段。";
            //        //    return Result.Failed;
            //        //}
            //        //var window = new PhaseSelectorView(document);
            //        //window.ShowDialog();
            //        //// 获取选中的元素并添加到输出集合
            //        //var selectedElements = window.GetSelectedElements();
            //        //if (selectedElements.Size > 0)
            //        //{
            //        //    foreach (Element element in selectedElements)
            //        //    {
            //        //        elements.Insert(element);
            //        //    }
            //        //    message = $"找到 {selectedElements.Size} 个符合条件的构件";
            //        //}

            //        ////PerformanceAdviserControl 通过PerformanceAdviser API执行性能规则检查，特别是检查门的面翻转(FacingFlipped)状态。
            //        ////主要是IPerformanceAdviserRule接口如何调用
            //        ////RuleInfo 规则信息数据类
            //        ////FlippedDoorCheck 实现IPerformanceAdviserRule的自定义规则，检查门是否面翻转
            //        ////TestDisplayDialog   WinForm窗体，显示规则列表供用户选择执行
            //        ////主要功能流程
            //        ////获取规则列表：从PerformanceAdviser获取所有已注册规则
            //        ////识别自定义规则：通过RuleId识别FlippedDoorCheck规则
            //        ////用户选择：在DataGridView中显示规则名称、描述、是否自定义规则
            //        ////执行检查：用户选择要运行的规则，调用PerformanceAdviser执行
            //        ////结果报告：FlippedDoorCheck将检查结果以FailureMessage形式报告到Revit
            //        //var performanceAdviser = PerformanceAdviser.GetPerformanceAdviser();
            //        //var document = commandData.Application.ActiveUIDocument.Document;
            //        //var window = new PerformanceCheckerView(performanceAdviser, document);
            //        //window.ShowDialog();
            //        //地阿妈存在较大问题，直接执行会崩溃。

            //        ////PathReinforcement用于查看和编辑路径钢筋(PathReinforcement)的属性，并提供几何预览。
            //        ////预览绘制	PictureBox + GDI+转为	DrawingVisual + Image是否有必要？
            //        //PathReinforcementView pathReinforcementView = new PathReinforcementView();
            //        //pathReinforcementView.Show();

            //        //PanelSchedule 用于显示获取选中元素的所有参数并格式化，类似Revit自带的"属性"面板。 已转移

            //        ////Openings OpeningInfoView在洞口处画X线，也有Vector类 比较复杂
            //        ////所有辅助类都在OpeningInfo 中。大概10个中等长度辅助族
            //        //OpeningInfoView opening = new OpeningInfoView(new OpeningViewModel(uiApp,new OpeningInfo(new Opening(),uiApp)));
            //        //opening.ShowDialog();

            //        ////ObjectViewer 查看选中元素的三维几何模型/分析模型及其参数信息。
            //        //只转义了主界面逻辑，MathUtil，Sketch，UCS，Vector，Para和ParaFactory都尚缺。GeometryData和Graphics2DData，Graphics3DData负责将构件转为GDI显示，也没有实现。
            //        //Element element = doc.GetElement(uiDoc.Selection.PickObject(ObjectType.Element, "Sth")) as Element;
            //        //ObjectViewerView objectViewerView = new ObjectViewerView(element,uiApp);
            //        //objectViewerView.ShowDialog();

            //        ////NewRoof 包括RoofManager和两种RoofWrapper 代码量太大只有核心翻译，form的主界面有500行？conv也不全
            //        ////创建两种类型的屋顶：迹线屋顶（FootPrintRoof）和拉伸屋顶（ExtrusionRoof）。
            //        ////RoofsManager 数据管理，收集Revit中的屋顶、标高、类型等信息
            //        ////RoofForm    主窗体，显示屋顶列表，创建 / 编辑屋顶
            //        ////RoofEditorForm 编辑窗体，使用PropertyGrid编辑屋顶属性
            //        ////FootPrintRoofWrapper    迹线屋顶的PropertyGrid包装器
            //        ////ExtrusionRoofWrapper    拉伸屋顶的PropertyGrid包装器
            //        ////FootPrintRoofLine   迹线屋顶单条边线的属性包装
            //        ////LevelConverter  标高类型转换器（用于PropertyGrid下拉选择）
            //        ////RoofItem ListView项，显示屋顶基本信息
            //        //RoofsManager roofsManager = new RoofsManager(commandData);
            //        //NewRoofView newRoofView = new NewRoofView(commandData, roofsManager);
            //        //newRoofView.ShowDialog();

            //        ////NewPathReinforcement Revit插件，用于在墙或楼板上创建路径钢筋（PathReinforcement）。又出现MathTool,PRofile交叉识别错误，需后续补充
            //        ////LineTool 直线/ 折线绘图工具，左键添加点，右键完成
            //        ////Profile / ProfileWall / ProfileFloor    处理几何转换和路径钢筋创建
            //        ////Matrix4 3D / 2D坐标转换矩阵（从引用的MathTools）
            //        //PathReinforcementEdit pathReinforcement =new PathReinforcementEdit(null);
            //        //pathReinforcement.ShowDialog();

            //        ////NewOpening 通用开洞工具 再次涉及大量几何元素生成和MathTool编辑方法 代码过长只有核心部分待后续补充
            //        ////用于在墙或楼板上创建各种形状的洞口（矩形、圆形、弧形、多边形）。
            //        ////ITool派生类 绘图工具（直线、矩形、圆形、弧形）
            //        ////Profile / ProfileWall / ProfileFloor    处理几何转换和洞口创建
            //        //NewOpeningView newOpeningView = new NewOpeningView(null);
            //        //newOpeningView.ShowDialog();

            //        //MultiThreading=WorkThread 对墙面进行热力图/应力分析的可视化展示，核心特点是将计算任务放在后台线程执行，通过Idling事件异步更新UI。
            //        //是否应改为Async await方式简化调用？？
            //        //new MultiThreadingFaceAnalysis(commandData);

            //        //MultistoryStairs 问题有点多，待测试 创建和管理多层楼梯（Multistory Stairs），包含三个独立命令： 命令类 功能
            //        //CreateMultistoryStairsCommand 从选中的单层楼梯创建多层楼梯
            //        //AddStairsCommand 向现有多层楼梯中添加层（通过选中标高）
            //        //RemoveStairsCommand 从多层楼梯中移除指定层

            //        ////MaterialProperties 砖和混凝土材质返回有问题，得看API是否改了
            //        ////Revit插件，用于修改结构构件（梁、柱、支撑）的材料属性：
            //        ////获取选中的结构构件
            //        ////显示当前材料属性
            //        ////允许用户切换材料类型（钢 / 混凝土等）
            //        ////修改材料的单位重量
            //        ////应用材料变更到Revit模型
            //        //// 检查选中元素数量
            //        //var selectedIds = uiDoc.Selection.GetElementIds();
            //        //if (selectedIds.Count != 1)
            //        //{
            //        //    TaskDialog.Show("Revit", "请选择一个结构构件（梁、柱或支撑）");
            //        //    return Result.Failed;
            //        //}
            //        //var selectedElement = doc.GetElement(selectedIds.First());
            //        //// 验证选中元素是否为有效的结构构件
            //        //if (!IsValidStructuralElement(selectedElement))
            //        //{
            //        //    TaskDialog.Show("Revit", "请选择一个结构构件（梁、柱或支撑）");
            //        //    return Result.Failed;
            //        //}
            //        //try
            //        //{
            //        //    var dataService = new MaterialPropertiesData(uiApp, selectedElement.Id);
            //        //    var window = new MaterialPropertiesView(dataService);
            //        //    using (var transaction = new Transaction(doc, "修改材料属性"))
            //        //    {
            //        //        transaction.Start();
            //        //        window.ShowDialog();
            //        //        transaction.Commit();
            //        //    }
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    TaskDialog.Show("错误", $"操作失败：{ex.Message}");
            //        //    return Result.Failed;
            //        //}

            //        //MASS 中的8个单独工具类 如果要开发造型相关得深入研究
            //        //DistanceToPanels 用于计算分割表面（Divided Surface）上的每个面板到用户指定参考点的距离，并将该距离值写入面板族实例的"Distance"参数中。需要预先选中一个族实例（FamilyInstance）作为距离测量的参考点.遍历当前Revit文档中的所有DividedSurface元素.对每个分割表面的U方向和V方向网格线进行双重循环遍历,通过IsSeedNode判断节点是否为有效种子节点（即存在面板的位置）..获取每个面板的族实例（GetTileFamilyInstance）,找到该族实例的"Distance"参数,计算面板中心点到参考点的三维欧氏距离,将距离值写入参数.
            //        //DividedSurfaceByIntersects 用于演示分割表面（Divided Surface）的交集元素（Intersection Element）的动态添加与移除操作。主要功能流程:获取分割表面,通过硬编码的元素ID（31519）获取目标分割表面,如果未找到，程序会失败并提示用户打开示例族文件。准备交集元素：参考平面和标高（GetPlanes）：3个元素（ID: 1027, 1071, 1072），模型线（GetLines）：6个模型线（ID: 31170~31395）。三步操作演示：步骤1：将参考平面和标高添加为分割表面的交集元素，用于分割表面；步骤2：移除所有已添加的交集元素（清空效果）；步骤3：将模型线添加为交集元素，用不同的元素类型分割表面。 典型用途包括：根据设计条件动态调整曲面分割方案，在不同分割方式之间切换（参考元素 vs 模型线），演示API对分割表面交互式控制的支持
            //        //ManipulateForm 通过API编程方式动态创建和操控放样形体（Loft Form），展示了Forms API中各种子元素操作方法。主要功能：创建放样形体，添加中间轮廓，操作轮廓上的边，分别向相反方向移动（±10单位），移动整个轮廓，演示MoveProfile方法，找到底部轮廓左下角的两个控制点，演示控制点级编辑，在顶部边和底部边之间添加一条连接边，移动新添加的边，演示子元素移动，找到中间轮廓上X坐标接近0的顶点。应用场景：参数化族创建：通过代码生成复杂几何形体，形体优化：验证F形式的API操作可行性，开发参考：演示完整的Form子元素操作API用法
            //        //MeasurePanelArea 批量测量分割表面（Divided Surface）的面板面积，并根据面积范围自动更换面板类型。设置面积范围（最小值/最大值），为三个区间选择对应的面板类型（小于最小值 / 范围内 / 大于最大值）自动将面板更换为用户指定的族类型，生成文本文件记录每个面板的ID和面积，统计三个区间的面板数量
            //        //NewForm 包含了所有种类体量造型方法，拉伸MakeExtrusionForm、融合MakeCapForm、旋转MakeRevolveForm、放样MakeSweptBlendForm、放样融合MakeLoftForm，以及通用方法FormUtils
            //        //PanelEdgeLengthAngle 计算幕墙面板（Curtain Panel）的各边长度和相邻边夹角，并将这些几何数据写入面板族实例的参数中。面板族必须包含以下8个实例参数（否则报错）Length1~4，Angle1~4。夹角计算原理AngleBetweenEdges方法：找到两条边的公共顶点（比较端点是否重合），获取公共顶点处的切线方向(BasisX)，调整方向使夹角指向内侧，通过点积公式 acos(v1·v2) 计算角度
            //        //ParameterValuesFromImage 根据图像数据设置分割表面面板的参数值，实现将灰度图像映射到建筑表皮面板上。设计意图：参数化表皮，根据图像亮度控制面板透明度、颜色或材质；图案生成 用黑白图像在建筑表皮上"绘制"；空设计    白色区域（灰度 = 0）删除面板，形成镂空效果；渐变控制    灰度值映射到0~1范围，控制参数化行为
            //        //PointCurveCreation 包含了七个工具类 PointsParabola在族编辑器中创建沿抛物线弧线分布的参考点（Reference Point）在Z-X平面上生成一系列参考点，这些点遵循幂函数曲线 z = x^p 的分布规律。PointsOnCurve 在族编辑器中创建参考点，并将这些参考点约束到一条模型曲线上，参考点跟随曲线移动。PointsFromExcel 读取指定Excel文件中的X、Y、Z坐标数据，为每一行数据创建一个参考点 。PointsFromTextFile 用于从CSV/文本文件中读取逗号分隔的三维坐标数据，并在族编辑器中批量创建参考点。SineCurve 创建一条通过点集的曲线，这些点遵循余弦函数 y = 10·cos(x) 的分布规律 在族编辑器中生成一系列按余弦函数分布的点，然后通过这些点创建一条平滑曲线。CatenaryCurve 创建基于悬链线方程分布的曲线（Catenary Curve），并生成多条不同缩放因子的曲线。在族编辑器中生成一系列按双曲余弦函数（悬链线）分布的点，通过这些点创建平滑的悬链线曲线，并绘制多组不同参数的曲线。CyclicSurface 创建基于双余弦函数曲面的放样形体（Loft Form），生成周期性波动的三维曲面。在族编辑器中通过沿X方向的一系列曲线创建放样曲面，每条曲线的点遵循 z = 50·(cos(x°) + cos(y°)) 的规律分布。

            //        //////0503 官方代码测试
            //        //NewHostedSweep 主体放样构件创建工具，是用于创建屋顶檐沟、封檐板、楼板边缘等建筑装饰构件的框架代码。
            //        //从Revit元素中提取几何信息（Solid实体）
            //        //识别可用于放置放样构件的边缘(Edge)
            //        //TrackBall用于实现3D视图的交互式旋转和缩放控制，常用于CAD/3D建模软件中的视图操控。
            //        //ElementGeometry Revit元素几何线框显示类，用于将Revit元素的3D实体(Solid)转换为2D线框并在GDI+图形上下文中绘制。
            //        //EdgeBinding Revit边绑定类，用于将Revit模型的边缘(Edge)转换为GDI+可绘制的2D图形，并提供交互式高亮和选择功能。

            //        //NewRebar 钢筋相关 跳过
            //        //MultiplanarRebar 钢筋相关 跳过

            //        ////MoveLinear
            //        ////Revit线性构件移动工具，主要功能：
            //        ////选中验证：
            //        ////检查用户是否选中了元素
            //        ////确保只选中一个元素
            //        ////验证选中的元素是基于线条的构件（LocationCurve）
            //        ////移动操作：
            //        ////获取线段的起点和终点
            //        ////将起点X坐标增加100单位
            //        ////将终点Y坐标增加100单位
            //        ////更新线段位置实现构件移动
            //        ////BUG分析：
            //        ////原代码移动逻辑有问题：起点和终点被移动到了不同方向，会导致线段倾斜而不是平移
            //        ////应该是整体平移而不是分别修改端点
            //        //new MoveLinear(commandData);

            //        ////ModelLines
            //        ////Revit插件程序的功能，并使用C# 7.3语法和WPF MVVM模式进行改写。程序功能分析
            //        ////这是一个Revit模型线创建与管理工具，主要功能：
            //        ////统计功能：统计当前文档中各类模型线的数量
            //        ////ModelLine（直线）、ModelArc（圆弧）、ModelEllipse（椭圆）、ModelHermiteSpline（埃尔米特样条曲线）、ModelNurbSpline（NURBS样条曲线）
            //        ////创建功能：创建新的模型线
            //        ////创建直线（通过起点、终点）、创建圆弧（通过起点、终点、弧上点）、创建椭圆 / 样条曲线（复制现有曲线并偏移）
            //        ////辅助功能：
            //        ////选择 / 创建草图平面、从现有曲线复制创建新曲线
            //        //try
            //        //{
            //        //    var _window = new ModelLineView(uiApp);
            //        //    _window.Show();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////ModelessForm_IdlingEvent 测试方法转为DoorOperator DS找错了重点，应该指执行条件不同 以后再说吧
            //        ////Revit门构件交互操作工具，主要功能：门的方向调整：
            //        ////Left / Right：调整门的左右开向（把手位置）
            //        ////In / Out：调整门的内外开启方向
            //        ////Rotate：同时翻转两个方向（相当于旋转180度）
            //        ////门删除功能：删除选中的门
            //        ////工作机制：
            //        ////使用无模式窗体实现非阻塞UI
            //        ////通过Request机制存储用户操作请求
            //        ////操作基于当前选中的门执行（而非列表选择）
            //        //DoorOperatorByIdleEvent doorOperatorByIdleEvent = new DoorOperatorByIdleEvent();
            //        //doorOperatorByIdleEvent.Show();

            //        ////ModelessForm_ExternalEvent 测试方法转为DoorOperator
            //        ////Revit门构件交互操作工具，主要功能：门的方向调整：
            //        ////Left / Right：调整门的左右开向（把手位置）
            //        ////In / Out：调整门的内外开启方向
            //        ////Rotate：同时翻转两个方向
            //        ////门删除功能：删除选中的门
            //        ////工作机制：
            //        ////使用无模式窗体(Modeless Form)实现非阻塞UI
            //        ////通过外部事件(External Event)机制确保线程安全
            //        //try
            //        //{
            //        //    var _window = new DoorOperatorView(uiApp); 
            //        //    _window.Show();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////MaterialQuantities 无界面 CalculateMaterialQuantities.txt生成在桌面
            //        ////Revit材质工程量计算工具，主要功能：计算三类构件的材质工程量：墙体(Wall)、楼板(Floor)、屋顶(Roof)
            //        ////两种计算模式：
            //        ////净用量(Net)：考虑门窗洞口、开洞等切割元素的实际用量
            //        ////毛用量(Gross)：删除所有切割元素后的完整用量
            //        ////输出内容：
            //        ////各材质的总面积(平方英尺)和体积(立方英尺); 按构件类型统计;按单个构件统计
            //        ////实现原理：
            //        ////通过临时删除洞口、门、窗等切割元素计算毛用量; 使用事务回滚确保不修改原模型
            //        //new MaterialQuantities(doc);

            //        //////0502 官方代码测试
            //        //Loads 官方结构荷载计算管理相关 跳过

            //        ////LevelsProperty DisplayUnitType有问题
            //        ////Revit标高管理工具，用于查看、修改、添加和删除Revit项目中的标高。核心功能
            //        ////显示所有标高 - 在DataGridView中显示标高的名称和高度
            //        ////编辑标高 - 支持直接修改标高名称和高度
            //        ////添加标高 - 新增自定义标高
            //        ////删除标高 - 删除选中的标高
            //        ////单位转换 - 支持Revit内部单位与显示单位的转换
            //        //try
            //        //{
            //        //    var window = new LevelsPropertyView(uiApp);
            //        //    var result = window.ShowDialog();
            //        //    return result == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //} 

            //        ////Journaling 官方日志功能实现
            //        ////Revit日志记录与重放工具，演示如何使用Revit的JournalData功能保存和恢复用户操作。核心功能
            //        ////首次运行 - 显示对话框收集墙体创建参数（类型、标高、起点、终点）
            //        ////创建墙体 - 根据用户输入创建墙体
            //        ////保存到日志 - 将参数保存到Revit日志中（墙体类型名称、标高ID、起点 / 终点坐标）
            //        ////重放操作 - 再次运行时从日志读取参数，自动创建相同墙体
            //        ////无需用户交互 - 有日志数据时直接创建，实现操作自动化
            //        //try
            //        //{
            //        //    if (commandData.Application.ActiveUIDocument?.Document == null)
            //        //    {
            //        //        message = "请先打开一个Revit项目文档";
            //        //        return Result.Failed;
            //        //    }

            //        //    var window = new JournalingView(commandData);
            //        //    var result = window.ShowDialog();

            //        //    return result == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////InvisibleParam 
            //        ////Revit共享参数创建工具，演示如何通过参数文件创建可见和不可见的共享参数。
            //        //new InvisibleParam(commandData);

            //        ////InPlaceFamilyAnalyzer 附加多余内容太多，DataGrid绑定有问题 待深化
            //        ////Revit内建族（In - Place Family）分析工具，用于查看内建族实例的属性并可视化其分析模型。核心功能
            //        ////选择内建族实例 - 用户选择一个具有分析模型的内建族
            //        ////显示属性 - 在PropertyGrid中显示实例的属性（ID、名称、族类型、结构类型等）
            //        ////3D模型可视化 - 在PictureBox中显示分析模型的3D轮廓，支持旋转交互
            //        ////矩阵变换 - 实现3D到2D的投影和旋转变换
            //        ////技术架构
            //        ////使用AnalyticalModel.GetCurves()获取分析模型的曲线
            //        ////实现3D矩阵变换（绕X / Y / Z轴旋转）
            //        ////自定义PictureBox3D控件处理鼠标交互
            //        //try
            //        //{
            //        //    var window = new InPlaceFamilyAnalyzerView(uiApp);
            //        //    var result = window.ShowDialog();
            //        //    return result == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //ImportExport 已基本实现了，需要的时候再看吧
            //        //视图相关格式：DWG、DXF、SAT、DWF、DGN、Image 使用 ExportWithViewsForm（需要选择视图）
            //        //Civil3D格式：使用专用 ExportCivil3DForm 并验证数据有效性
            //        //简单格式：GBXML、FBX 直接使用 SaveFileDialog 选择路径

            //        //CreateOrthogonalGrid 仅转正交轴网生成逻辑
            //        ////GridCreation有三种方法 提取公共Validation验证类还是用了WinForm待替换
            //        ////建立正交轴网
            //        ////建立弧线放射轴网
            //        ////基于选择线建立轴网
            //        ////正交轴网生成代码
            //        //try
            //        //{
            //        //    // 显示WPF窗口
            //        //    var window = new CreateOrthogonalGridView(uiApp);
            //        //    var result = window.ShowDialog();
            //        //    //var result = window.ShowModal();
            //        //    return result == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (System.Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //RevitDefaultFamilyTypes  Revit默认族类型管理器，用于查看和修改Revit中各种族类别的默认类型设置
            //        //列出所有族类别（门窗、家具、照明设备等）
            //        //显示每个类别的有效族类型
            //        //查看和修改默认族类型
            //        //支持特殊类别：MatchModel和MatchDetail（组件类型）

            //        //RevitDefaultElementTypes 定义并非一般Window而是page，暂不深究实现
            //        //Revit默认元素类型管理器，用于查看和修改Revit中各种元素类型的默认设置。核心功能
            //        //显示所有元素类型组（如墙类型、楼板类型、尺寸标注类型等）
            //        //列出每个组的有效候选类型
            //        //查看当前的默认类型
            //        //修改默认类型（通过下拉选择）
            //        //try
            //        //{
            //        //    if (uiDoc?.Document == null)
            //        //    {
            //        //        message = "没有活动的文档";
            //        //        return Result.Failed;
            //        //    }
            //        //    // 创建视图模型
            //        //    var viewModel = new DefaultElementTypesViewModel(uiApp);
            //        //    viewModel.SetDocument(uiDoc.Document);
            //        //    // 创建视图
            //        //    var view = new DefaultElementTypesView();
            //        //    view.SetViewModel(viewModel);
            //        //    // 注册并显示可停靠面板
            //        //    var paneId = DefaultElementTypesView.PaneId;
            //        //    var pane = uiApp.GetDockablePane(paneId);
            //        //    if (pane == null)
            //        //    {
            //        //        uiApp.RegisterDockablePane(paneId, "默认元素类型管理器", view);
            //        //        pane = uiApp.GetDockablePane(paneId);
            //        //    }
            //        //    else
            //        //    {
            //        //        // 更新现有面板内容
            //        //        //pane.Close();
            //        //        uiApp.RegisterDockablePane(paneId, "默认元素类型管理器", view);
            //        //        pane = uiApp.GetDockablePane(paneId);
            //        //    }
            //        //    // 显示面板
            //        //    pane.Show();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////GeometryCreation_BooleanOperation 几何布尔运算？？RevitCSGGenerator
            //        ////Revit CSG（Constructive Solid Geometry，构造实体几何）工具，用于创建和显示布尔运算后的3D实体。核心功能
            //        ////创建5个基本几何体：立方体、球体、沿X / Y / Z轴的圆柱体
            //        ////执行布尔运算：并集、交集、差集
            //        ////构建CSG树：按照特定顺序组合几何体
            //        ////可视化显示：在Revit中创建3D视图并着色显示结果
            //        //new RevitCSGGenerator(commandData);

            //        ////GenericStructuralConnection
            //        ////Revit结构连接管理插件，提供以下功能：通用结构连接操作：
            //        ////创建：选择结构构件创建通用连接
            //        ////删除：删除选中的连接
            //        ////读取：显示连接信息（ID、类型、连接的构件ID）
            //        ////更新：向现有连接添加更多构件
            //        ////详细结构连接操作：
            //        ////创建：创建特定类型的详细连接（如US夹持角钢）
            //        ////更改：更改连接类型（如改为剪切板）
            //        ////复制：复制连接（偏移20单位）
            //        ////匹配属性：在两个连接间复制属性
            //        ////重置：将详细连接恢复为通用类型
            //        //try
            //        //{
            //        //    // 创建并显示WPF窗口
            //        //    var window = new GenericStructuralConnectionView(uiDoc);
            //        //    //// 设置Revit作为父窗口，确保窗口模态正确
            //        //    //var revitWindow = new WindowInteropHelper(uiDoc.Application.MainWindowHandle).Handle;
            //        //    //new WindowInteropHelper(window).Owner = revitWindow;
            //        //    var result = window.ShowDialog();
            //        //    return result == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////GenerateFloor 
            //        ////Revit 基于选中墙体自动生成楼板工具，用户选中一组构成封闭轮廓的墙体，程序自动分析墙体轮廓并生成对应的结构楼板。
            //        //try
            //        //{
            //        //    var window = new GenerateFloorView(commandData.Application);
            //        //    window.ShowDialog();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (System.Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //////0501 官方代码测试
            //        ////界面有点问题，难得调用Document来源于creation的而不是db
            //        ////FrameBuilder 梁相关工具 主要是建模，也有改类型名和赋值类型的界面，暂未细分
            //        ////Revit 结构框架自动生成工具，用于批量创建柱、梁、支撑组成的建筑结构框架。核心功能
            //        ////批量生成结构柱：按矩阵排列创建结构柱
            //        ////自动生成梁：在柱顶之间创建水平梁
            //        ////自动生成支撑：在柱间创建 X 形斜撑
            //        ////多楼层支持：可生成多楼层结构
            //        ////类型管理：支持复制、编辑结构构件类型参数
            //        //try
            //        //{
            //        //    var window = new StructuralFrameBuilderView(commandData.Application);
            //        //    window.ShowDialog();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (System.Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //FreeFormElement Revit 负型块（Negative Block）创建工具，用于基于现有几何体创建与其互补的负空间族构件。
            //        //用户选择一个目标元素（如家具、设备）和一组边界曲线，自动创建一个与其外部形状互补的负型块家族实例。
            //        //TargetElementSelectionFilter	过滤目标元素	元素必须包含有效实体（Solid）
            //        //BoundarySelectionFilter 过滤边界曲线  必须是曲线元素，位于 XY 平面，支持 Line/ Arc
            //        //空间预留和模具设计工具，通过实体布尔运算自动生成几何体的互补形状，适用于需要精确切割或预留空间的设计场景。

            //        ////FoundationSlab 初始化有空值bug，GeometryDrawingService方法用于在界面重绘概要，是不是比GDI32更新？
            //        ////Revit 基础筏板自动创建工具，用于分析建筑模型中的底层楼板，并自动生成相应的基础筏板。核心功能
            //        ////识别底层楼板：找到最低标高处所有非结构楼板
            //        ////图形化预览：显示楼板轮廓和选中的八角形区域
            //        ////交互选择：用户可选择需要生成基础筏板的楼板
            //        ////批量生成：自动将选中的楼板替换为基础筏板
            //        //try
            //        //{
            //        //    var window = new FoundationSlabView(commandData.Application);
            //        //    window.ShowDialog();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////FireRating VB转C#  缺door的Parameter扩展方法，和Excel库 需求不大
            //        //Revit 防火等级参数管理工具集，包含三个命令：
            //        //1.ApplyParameter - 应用参数
            //        //创建共享参数文件（FireRating.txt）
            //        //在 Revit 中创建 / 获取 "Fire Rating" 共享参数
            //        //将参数绑定到"门"类别
            //        //2.ExportFireRating - 导出数据
            //        //获取所有门的 Fire Rating 参数值
            //        //导出到 Excel 文件（FireRating.xls）
            //        //3.ImportFireRating - 导入数据
            //        //从 Excel 文件读取防火等级数据
            //        //批量更新门的 Fire Rating 参数值
            //        //try
            //        //{
            //        //    var mainWindow = new FireRatingManagerView();
            //        //    var viewModel = new FireRatingManagerViewModel(commandData.Application);
            //        //    mainWindow.DataContext = viewModel;
            //        //    mainWindow.ShowDialog();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////SortFamilyParametersView  
            //        ////Revit 族文件参数排序工具，包含两个功能：
            //        ////1.SortFamilyFilesParamsForm
            //        ////功能：批量处理指定目录下的族文件（.rfa），对其中的参数进行排序
            //        ////操作：选择文件夹 → 选择排序方式（A→Z 或 Z→A）→ 批量修改族参数顺序
            //        ////2.SortLoadedFamiliesParamsForm
            //        ////功能：对当前 Revit 文档中已加载的族的参数进行排序
            //        ////操作：选择排序方式（A→Z 或 Z→A）→ 立即执行
            //        //try
            //        //{
            //        //    var mainWindow = new SortFamilyParametersView(commandData.Application);
            //        //    mainWindow.ShowDialog();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //FabricationPartLayout  Revit 预制加工（Fabrication）工具集 暂无需求
            //        //Ancillaries	查询预制构件的附件信息	FabricationPart.GetPartAncillaryUsage()
            //        //ButtonGroupExclusions 设置服务按钮和组的排除项    OverrideServiceButtonExclusion(), SetServiceGroupExclusions()
            //        //ConvertToFabrication 将设计元素转换为预制构件    DesignToFabricationConverter.Convert()
            //        //CustomData 预制构件自定义数据管理工具，提供了查询和设置预制构件自定义数据的功能。
            //        //ExportToPCF Revit 预制构件 PCF 文件导出工具，用于将选中的预制构件导出为 PCF（Pipe Component File，管道组件文件）格式。
            //        //FabricationPartLayout Revit 预制构件布局自动创建工具，通过代码自动化生成复杂的 HVAC（暖通空调）和管道系统的预制构件布局。展示了 Revit Fabrication API 的几乎所有核心功能，适合作为预制加工二次开发的参考模板。
            //        //HangorRods Revit 预制构件吊架（Hanger）吊杆管理工具集，包含5个独立命令，用于控制吊架吊杆的挂接状态、长度和结构延伸长度。
            //        //OptimizeStraights Revit 预制构件直管长度优化工具，用于自动优化选中预制构件中直管段（Straight Parts）的长度。
            //        //PartInfo Revit 预制构件信息查询工具，用于显示选中预制构件的详细属性和参数。
            //        //PartRenumber Revit 预制构件自动重编号工具，用于为选中的预制构件自动生成并分配统一的编号（Item Number）。
            //        //SplitStraight Revit 预制直管段分割工具，用于将选中的预制直管构件从中点位置分割成两个独立的构件
            //        //StretchAndFit Revit 预制构件拉伸适配工具，用于将一个预制构件拉伸并连接到另一个目标构件上，自动生成中间的连接构件。。将起点构件（非直管 / 非三通 / 非吊架）的空闲连接器拉伸，使其连接到目标构件的空闲连接器上，并自动生成适配的连接段。

            //        //ExternalResourceUIServer 暂无需求
            //        //Revit 外部资源 UI 服务器（External Resource UI Server）示例，作为上一个问题的配套 UI 层组件，负责处理外部资源加载过程中的用户交互和结果反馈。
            //        //ExternalResourceDBServerRevit 外部资源服务器（External Resource Server）示例程序，演示了如何为 Revit 创建自定义的资源提供程序，用于动态提供图集数据（Keynotes）和 Revit 链接文件。核心功能
            //        //1.图集数据（Keynotes）服务
            //        //为德国和法国用户从虚拟数据库提供图集数据
            //        //为其他语言用户从本地文件提供图集数据
            //        //支持不同版本的图集数据管理
            //        //2.Revit 链接服务
            //        //从服务器提供 Revit 链接文件
            //        //自动缓存到本地
            //        //支持共享坐标更新回传
            //        //两者配合实现完整的 Revit 外部资源服务：DB Server 负责数据和逻辑，UI Server 负责交互和反馈。

            //        //ExternalCommandRegistration Revit 外部命令注册示例程序，演示了 Revit 插件开发的几个核心概念：外部命令、命令可用性控制和应用生命周期管理。

            //        //ExtensibleStorage 这两个相关方法DS转义非常糟糕 Gemini得全部重做
            //        //Revit 可扩展存储管理工具集，提供了查询和删除文档中所有扩展存储数据的功能。核心功能
            //        //存储查询（QueryStorage）：列出当前文档中所有包含扩展存储的 Schema 和元素信息
            //        //存储删除（DeleteStorage）：删除当前文档中所有扩展存储数据
            //        //工具类（StorageUtility）：提供通用的存储查询辅助方法
            //        //new ExtensibleStorageStatistics(commandData);
            //        //new ExtensibleStorageDeletion(commandData);

            //        //ExtensibleStorageManager
            //        ////Revit 可扩展存储（Extensible Storage）管理工具，用于创建、管理和操作 Revit 的扩展存储数据。核心功能
            //        ////创建 Schema：在 Revit 文档中创建自定义数据架构
            //        ////存储数据：将数据存储到 ProjectInformation 元素中
            //        ////导入 / 导出 XML：支持 Schema 的序列化和反序列化
            //        ////查询编辑：查询和编辑已存储的 Entity 数据
            //        ////支持复杂数据类型：基本类型、数组、字典、子实体等
            //        //try
            //        //{
            //        //    var document = commandData.Application.ActiveUIDocument.Document;
            //        //    var addInId = commandData.Application.ActiveAddInId.GetGUID().ToString();
            //        //    var mainWindow = new ExtensibleStorageManagerView();
            //        //    var viewModel = new ExtensibleStorageManagerViewModel(document, addInId);
            //        //    mainWindow.DataContext = viewModel;
            //        //    mainWindow.ShowDialog();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}


            //        //ErrorHandling Gemini分析过，待想办法批量处理

            //        //EnergyAnalysisModel 跳过，没啥需求

            //        //ElementsBatchCreator 增补DocumentExtensions中方法待测试
            //        ////Revit 批量创建元素工具，演示如何使用 Revit API 的批量创建方法一次性生成多种类型的建筑元素。
            //        ////核心功能
            //        ////批量创建区域（Area）：在指定楼层创建多个区域
            //        ////批量创建结构柱（Column）：在指定位置创建多个结构柱
            //        ////批量创建房间（Room）：在封闭区域内创建多个房间
            //        ////批量创建文字注释（TextNote）：在视图中创建多个文字注释
            //        ////批量创建墙体（Wall）：创建多种形状的墙体（直墙、弧形墙）
            //        //try
            //        //{
            //        //    var batchCreator = new ElementsBatchCreator(commandData);
            //        //    var result = batchCreator.CreateAllElements();

            //        //    if (!result)
            //        //    {
            //        //        message = "部分元素创建失败，请查看详细信息。";
            //        //        return Result.Failed;
            //        //    }

            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = $"批量创建失败：{ex.Message}";
            //        //    return Result.Failed;
            //        //}




            //        ////DynamicModelUpdate =>  DMUAssociativeSectionUpdate
            //        ////计算旋转角度 应提取作为公共方法
            //        ////Revit 关联剖面更新器，实现剖面视图与窗户元素的动态关联，当窗户移动或修改时，剖面视图自动跟随调整位置和方向。核心功能
            //        ////关联剖面与窗户：用户选择一个剖面视图和一个窗户，建立二者之间的关联关系
            //        ////自动跟随更新：当窗户位置或方向改变时，剖面视图自动调整位置和角度
            //        ////智能方向计算：根据窗户的朝向自动计算剖面的旋转角度
            //        ////动态注册 / 注销：使用 Revit Updater 机制监听元素变化
            //        //new DMUAssociativeSectionUpdate(commandData);

            //        //DWGFamilyCreation 项目如果需要表达是否有必要重建
            //        // 族文档 DWG 导入工具，主要功能是在族编辑环境中将 DWG 文件导入并创建参数化族。
            //        //核心功能
            //        //验证文档类型：确保当前文档是族文档（.rfa）
            //        //查找目标视图：在族文档中找到名为 "Ref. Level" 的非模板楼层平面视图
            //        //导入 DWG 文件：将指定的 Desk.dwg 文件导入到族文档中
            //        //添加类型参数：自动添加两个族类型参数记录导入信息

            //        ////Revit 视图复制工具，主要功能是将一个文档中的明细表视图和草图视图复制到另一个打开的文档中。核心功能
            //        ////复制明细表（ViewSchedule）：将源文档中的明细表复制到目标文档
            //        ////复制草图视图（ViewDrafting）：复制草图视图及其内部的所有详图元素
            //        ////智能处理依赖关系：使用 CopyElements API 确保依赖元素只被复制一次
            //        ////自动处理冲突：通过自定义处理器处理重复类型名称和警告消息
            //        ////技术要点
            //        ////要求同时打开两个 Revit 文档
            //        ////使用 ElementTransformUtils.CopyElements 跨文档复制
            //        ////使用 IDuplicateTypeNamesHandler 自动处理类型名称冲突
            //        ////使用 IFailuresPreprocessor 过滤警告消息
            //        //DuplicateView duplicateView = new DuplicateView();
            //        //var app = commandData.Application.Application;
            //        //var currentDoc = commandData.Application.ActiveUIDocument.Document;
            //        //// 查找目标文档：必须恰好有两个打开的文档
            //        //var openDocs = app.Documents.Cast<Document>().ToList();
            //        //if (openDocs.Count != 2)
            //        //{
            //        //    TaskDialog.Show("无目标文档",
            //        //        "此工具需要同时打开两个文档（一个源文档和一个目标文档）");
            //        //    return Result.Cancelled;
            //        //}
            //        //// 确定目标文档（不是当前文档的那个）
            //        //var targetDoc = openDocs.FirstOrDefault(d => d.Title != currentDoc.Title);
            //        //if (targetDoc == null)
            //        //{
            //        //    message = "无法确定目标文档";
            //        //    return Result.Failed;
            //        //}
            //        //// 收集当前文档中的所有明细表和草图视图
            //        //var collector = new FilteredElementCollector(currentDoc);
            //        //// 筛选明细表和草图视图类型
            //        //var viewTypes = new List<Type> { typeof(ViewSchedule), typeof(ViewDrafting) };
            //        //var multiFilter = new ElementMulticlassFilter(viewTypes);
            //        //collector.WherePasses(multiFilter);
            //        //// 跳过视图特定明细表（如修订明细表），这些不能独立复制
            //        //collector.WhereElementIsViewIndependent();
            //        //// 复制明细表
            //        //var schedules = collector.OfType<ViewSchedule>().ToList();
            //        //if (schedules.Any())
            //        //{
            //        //    DuplicateViewUtils.DuplicateSchedules(currentDoc, schedules, targetDoc);
            //        //}
            //        //// 复制草图视图及其内容
            //        //var draftingViews = collector.OfType<ViewDrafting>().ToList();
            //        //var newDetailCount = 0;
            //        //if (draftingViews.Any())
            //        //{
            //        //    newDetailCount = DuplicateViewUtils.DuplicateDraftingViews(
            //        //        currentDoc, draftingViews, targetDoc);
            //        //}
            //        //// 显示统计结果
            //        //TaskDialog.Show("复制统计", $"复制完成：\n" + $"\t{schedules.Count} 个明细表。\n" +
            //        //    $"\t{draftingViews.Count} 个草图视图。\n" + $"\t{newDetailCount} 个新详图元素。");


            //        //高级功能先有个印象以后再考虑是否深挖
            //        //DuplicateGraphics管理通过 DirectContext3D 绘制的自定义图形。主要包含两个外部命令：
            //        //1.CommandDuplicateGraphics - 复制图形命令
            //        //2.CommandClearExternalGraphics - 清除图形命令
            //        //DirectContext3D 是 Revit API 提供的底层图形绘制接口，允许开发者：
            //        //直接绘制：绕过 Revit 元素系统，直接在视图上绘制几何图形
            //        //高性能渲染：适合大量动态图形的实时显示
            //        //临时视觉反馈：用于选择高亮、分析结果展示、测量标注等

            //        //DoorSwing 门摆向修改，如果跟族关联，那似乎没啥需求
            //        //Revit插件，用于管理门的开向（左开/右开）和相关参数。我来分析程序功能并使用C# 7.3语法和WPF MVVM模式重构。
            //        //初始化门开向：根据门的几何形状和国家标准，设置门的开向参数（左开 / 右开 / 双开等）
            //        //更新门参数：更新门实例的开向、内外门标志、从房间 / 到房间信息
            //        //更新门几何：根据从房间 / 到房间信息调整门的几何方向
            //        //自动保存更新：在文档保存时自动更新门信息

            //        ////0430 官方代码测试
            //        //DockableDialogs 可停靠窗口实现，等需要时再测暂跳过

            //        //DisplacementElementAnimation
            //        //Revit 位移结构模型动画工具，主要功能包括：
            //        //位移元素动画：对 Revit 中设置了位移（Displacement）的结构模型元素进行动画演示
            //        //两种动画模式：
            //        //自动播放模式：连续播放完整动画
            //        //步进模式：手动控制动画步骤，逐帧推进

            //        //CommandDisabler 不好测试，没啥场合应用
            //        //Revit命令禁用工具，主要功能包括：
            //        //启动时拦截指定命令：在Revit启动时查找并绑定目标命令
            //        //禁用命令执行：当用户尝试执行该命令时，拦截并显示提示信息
            //        //关闭时清理绑定：在Revit关闭时移除命令绑定

            //        ////FindSouthFacingWalls 找南向墙、南向窗的方法比较乱 参考价值一般
            //        ////Revit朝南外墙查找工具，主要功能包括：
            //        ////收集外墙：筛选出所有外墙类型（Function参数为Exterior）
            //        ////计算朝向：通过墙的方向向量计算外法线方向
            //        ////判断朝南：检查法线方向是否在朝南范围内（±45度）
            //        ////两种模式：支持使用项目北向或默认坐标系
            //        ////选中结果：将朝南的外墙添加到当前选择集中
            //        //FindSouthFacingWalls findSouthFacingWalls = new FindSouthFacingWalls(commandData);

            //        ////DimensionHorizontalMover 待测试
            //        ////Revit尺寸标注水平移动工具，主要功能包括：
            //        ////沿尺寸线方向移动引线：将尺寸标注的引线端点沿尺寸线方向水平移动固定距离（-10单位）
            //        ////支持多线段尺寸：处理包含多个线段的尺寸标注
            //        ////批量处理：支持同时处理多个选中的尺寸标注
            //        //DimensionHorizontalMover dimensionHorizontalMover = new DimensionHorizontalMover(commandData);

            //        ////DimensionMoveToPickedPoint 待测试
            //        ////Revit尺寸标注引线端点移动工具，主要功能包括：
            //        ////选择尺寸标注：获取当前选中的尺寸标注元素
            //        ////拾取目标点：让用户在视图中拾取一个点作为引线的新端点
            //        ////移动引线端点：将尺寸标注的引线端点移动到拾取的位置
            //        ////处理多线段尺寸：支持包含多个线段的尺寸标注，按顺序偏移设置各线段端点
            //        //DimensionMoveToPickedPoint moveToPickedPoint = new DimensionMoveToPickedPoint(commandData);

            //        //DesignOptionView 没啥实际作用
            //        ////Revit设计选项查看工具，主要功能包括：
            //        ////收集设计选项：从当前Revit文档中收集所有设计选项
            //        ////显示列表：在对话框中以列表形式显示所有设计选项的名称
            //        ////查看信息：用户可以查看当前文档中存在哪些设计选项
            //        //try
            //        //{
            //        //    var window = new DesignOptionView();
            //        //    var viewModel = new DesignOptionViewModel(commandData);
            //        //    window.DataContext = viewModel;

            //        //    // 获取Revit主窗口并设置为所有者
            //        //    var revitHandle = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            //        //    if (revitHandle != IntPtr.Zero)
            //        //    {
            //        //        var helper = new WindowInteropHelper(window);
            //        //        helper.Owner = revitHandle;
            //        //    }

            //        //    return window.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //DimensionCleaner 功能可用，需要先选择有点操作反直觉 增补DocumentExtensions中方法待测试
            //        //Revit尺寸标注批量删除工具，主要功能包括：
            //        //获取Revit选中的元素：从当前选择集中获取所有选中的元素
            //        //筛选未固定的尺寸标注：过滤出类型为Dimension且未被固定(Pinned = false)的尺寸标注
            //        //批量删除：在事务中批量删除所有符合条件的尺寸标注
            //        //DimensionCleaner dimensionCleaner = new DimensionCleaner(commandData);

            //        ////DeckPropertyView 对理解楼板有点用，实际作用不大
            //        ////Revit楼板 / 压型钢板属性查看工具，主要功能包括：
            //        ////选择楼板 / 压型钢板：从Revit中选中一个或多个楼板元素
            //        ////解析复合结构：读取楼板类型中的复合结构层
            //        ////识别压型钢板层：检测并专门处理压型钢板（Deck）层
            //        ////显示属性信息：展示材料、厚度、压型钢板轮廓参数等详细信息
            //        //try
            //        //{
            //        //    var window = new DeckPropertyView();
            //        //    var viewModel = new DeckPropertyViewModel(commandData);
            //        //    window.DataContext = viewModel;
            //        //    // 获取Revit主窗口并设置为所有者
            //        //    var revitHandle = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            //        //    if (revitHandle != IntPtr.Zero)
            //        //    {
            //        //        var helper = new WindowInteropHelper(window);
            //        //        helper.Owner = revitHandle;
            //        //    }
            //        //    return window.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////DatumPropagationView 3个工具的界面增加了不少元素，跟原始意图相差很大
            //        ////Revit基准线（轴线 / 标高 / 参照平面）范围传播工具，主要功能包括：
            //        ////选择基准线：从当前选中的基准线中获取一个作为源
            //        ////获取传播视图列表：获取该基准线可以传播到的所有视图
            //        ////选择目标视图：用户勾选需要应用相同范围设置的视图
            //        ////传播范围：将当前视图中的基准线范围设置传播到选中的目标视图
            //        //try
            //        //{
            //        //    var window = new DatumPropagationView(commandData);
            //        //    var viewModel = new DatumPropagationViewModel(commandData);
            //        //    window.DataContext = viewModel;
            //        //    // 获取Revit主窗口并设置为所有者
            //        //    var revitHandle = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            //        //    if (revitHandle != IntPtr.Zero)
            //        //    {
            //        //        var helper = new WindowInteropHelper(window);
            //        //        helper.Owner = revitHandle;
            //        //    }
            //        //    return window.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////DatumAlignment.可视化修改？没啥意义吧
            //        ////Revit基准线（轴线/标高/参照平面）对齐工具，主要功能包括：
            //        ////选择参考基准线：从选中的基准线中选择一条作为对齐参考
            //        ////对齐其他基准线：将所有选中的基准线按照参考基准线的方向对齐（X / Y / Z方向）
            //        //try
            //        //{
            //        //    var window = new DatumAlignmentView(commandData);
            //        //    var viewModel = new DatumAlignmentViewModel(commandData);
            //        //    window.DataContext = viewModel;
            //        //    // 获取Revit主窗口并设置为所有者
            //        //    var revitHandle = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            //        //    if (revitHandle != IntPtr.Zero)
            //        //    {
            //        //        var helper = new WindowInteropHelper(window);
            //        //        helper.Owner = revitHandle;
            //        //    }
            //        //    return window.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////DatumStyleModification 可视化修改？没啥意义吧
            //        ////Revit基准线（标高 / 轴线 / 参照平面）样式修改工具，主要功能包括：
            //        ////控制基准线两端的气泡显示 / 隐藏
            //        ////添加 / 删除基准线两端的弯头（肘部）
            //        ////切换基准线端点的2D / 3D范围模式
            //        //try
            //        //{
            //        //    var window = new DatumStyleModificationView(commandData);
            //        //    // 获取Revit主窗口句柄并设置为所有者
            //        //    var revitWindow = System.Diagnostics.Process
            //        //        .GetCurrentProcess()
            //        //        .MainWindowHandle;
            //        //    if (revitWindow != IntPtr.Zero)
            //        //    {
            //        //        var helper = new System.Windows.Interop.WindowInteropHelper(window);
            //        //        helper.Owner = revitWindow;
            //        //    }
            //        //    return window.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //CreateCurvedBeam 问题是
            //        ////Revit弧形梁创建工具，主要功能包括：
            //        ////选择梁类型：从项目中加载所有结构框架族类型
            //        ////选择标高：选择梁的放置标高
            //        ////创建三种曲线梁：圆弧梁、椭圆弧梁、样条曲线梁
            //        //// 创建WPF窗口并设置为Revit主窗口的所有者
            //        //var mainWindow = new CreateCurvedBeamView(commandData);
            //        //mainWindow.Owner = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle != IntPtr.Zero
            //        //    ? System.Windows.Interop.HwndSource.FromHwnd(
            //        //        System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle)?.RootVisual as CreateCurvedBeamView
            //        //    : null;
            //        ////// 设置数据上下文，传入commandData
            //        ////var viewModel = new CreateCurvedBeamViewModel(commandData);
            //        ////mainWindow.DataContext = viewModel;
            //        //// 显示模态窗口
            //        ////mainWindow.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;
            //        //mainWindow.ShowDialog();

            //        ////CurtainWallGrid 也包括了MathTools的Vector部分还有Matrix 超长方法代码超过5k行，仅生成主干框架部分后续待补
            //        ////Revit幕墙网格编辑工具，主要功能包括：
            //        ////创建幕墙：在指定视图中绘制基线，选择幕墙类型创建幕墙
            //        ////编辑网格：添加 / 删除U / V方向网格线、添加 / 恢复网格线段、锁定 / 解锁网格线、移动网格线
            //        ////添加 / 删除竖梃
            //        ////查看网格属性
            //        //var window = new CreateCurtainWallView(commandData);
            //        //var result = window.ShowDialog();

            //        //CurtainSystem 体系比较庞大，先绕过Command 人口方法，Vector方法提出来先看看四维齐次坐标向量类
            //        //四维向量类，主要用于三维空间计算（第四分量W默认为1.0，常用于齐次坐标）。主要功能包括：
            //        //存储X、Y、Z、W四个分量
            //        //支持从Revit的XYZ类型转换
            //        //计算两个向量的叉积（得到法向量）
            //        //原始代码存在一个小问题：CrossProduct方法没有设置结果向量的W分量，会使用默认值1.0。在齐次坐标系中，叉积结果应是方向向量（垂直于平面的法向量），W应为0而非1。改写版本已修正。

            //        //CreateWallsUnderBeam 大致成功，待完善
            //        ////Revit 在梁下方创建墙体插件，主要功能：
            //        ////选择梁 - 用户选择一根或多根水平梁
            //        ////验证梁为水平 - 检查每根梁的分析模型线是否为水平
            //        ////选择墙体类型 - 通过对话框选择墙体类型和是否结构墙
            //        ////创建墙体 - 沿每根梁的分析模型线创建墙体，位于梁下方
            //        //try
            //        //{
            //        //    var window = new CreateWallsUnderBeamView(commandData);
            //        //    var result = window.ShowDialog();
            //        //    return result == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (System.Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////0429 官方代码测试
            //        ////WallFromBeamsCreatView，有GeometryHelper参考，DataLoadingService类重叠
            //        ////Revit 基于梁轮廓创建墙体插件，主要功能：
            //        ////选择梁 - 用户选择多根梁（首尾相连形成闭合轮廓）
            //        ////验证垂直平面 - 检查所有梁是否在同一垂直平面内
            //        ////验证闭合轮廓 - 检查梁是否能形成闭合轮廓
            //        ////选择墙体类型 - 通过对话框选择墙体类型和是否结构墙
            //        ////创建墙体 - 沿着梁轮廓创建墙体，并设置标高和偏移
            //        //try
            //        //{
            //        //    var window = new WallFromBeamsCreatView(commandData);
            //        //    var result = window.ShowDialog();
            //        //    return result == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (System.Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        ////SectionViewCreator 有XYZMath方法可调用 功能基本可直接使用
            //        ////Revit 剖面视图自动创建插件，主要功能：
            //        ////选择线性元素 - 支持墙体(Wall)、梁(Beam)、楼板(Floor)
            //        ////计算截面位置 - 自动计算元素的中点作为剖面位置
            //        ////计算视图方向 - 根据元素类型确定剖面的方向和范围
            //        ////创建剖面视图 - 在元素中点处生成垂直剖面图
            //        ////创建详图视图 - 额外功能，创建空白详图视图
            //        ////try
            //        ////{
            //        ////    var document = commandData.Application.ActiveUIDocument.Document;
            //        ////    var transaction = new Transaction(document, "创建详图视图");
            //        ////    transaction.Start();
            //        ////    var collector = new FilteredElementCollector(document);
            //        ////    var viewFamilyType = collector
            //        ////        .OfClass(typeof(ViewFamilyType))
            //        ////        .Cast<ViewFamilyType>()
            //        ////        .FirstOrDefault(v => v.ViewFamily == ViewFamily.Drafting);
            //        ////    if (viewFamilyType is null)
            //        ////    {
            //        ////        return Result.Failed;
            //        ////    }
            //        ////    else
            //        ////    {  
            //        ////        ViewDrafting draftingView = ViewDrafting.Create(document, viewFamilyType.Id);
            //        ////        if (draftingView is null)
            //        ////        {
            //        ////            message = "无法创建详图视图";
            //        ////            transaction.RollBack();
            //        ////            return Result.Failed;
            //        ////        }
            //        ////        transaction.Commit();
            //        ////        TaskDialog.Show("Revit", $"详图视图创建成功！视图名称: {draftingView.Name}");
            //        ////    }
            //        ////    return Result.Succeeded;
            //        ////}
            //        ////catch (Exception ex)
            //        ////{
            //        ////    message = ex.Message;
            //        ////    return Result.Failed;
            //        ////}
            //        ////下一句与上面是两种方式生成剖面
            //        //SectionViewCreator sectionViewCreator = new SectionViewCreator(commandData);

            //        ////TrussCreator GeometryExtensions与AirHandlerCreator 共享partial class 
            //        ////Revit 桁架族创建插件，主要功能：
            //        ////在桁架族文档中创建单榀桁架 - 使用参考平面构建桁架几何
            //        ////创建桁架构件 - 生成上弦杆、下弦杆、腹杆等
            //        ////添加对齐约束 - 将桁架线锁定到参考平面
            //        ////添加角度尺寸约束 - 确保腹杆角度可调且稳定
            //        //TrussCreator trussCreator =new TrussCreator(commandData);

            //        ////主要功能用不上，有一些几何基本方法GeometryDataService GeometryService(RevitBeamSystemCreatorView也有)可参考
            //        ////Revit 区域钢筋创建插件，主要功能：
            //        ////选择结构元素 - 支持墙体(Wall)和楼板(Floor)
            //        ////验证几何条件 - 检查选中的元素是否为矩形、垂直 / 水平面
            //        ////设置钢筋参数 - 通过属性网格配置布局规则、钢筋层方向等
            //        ////创建区域钢筋 - 根据配置参数自动生成AreaReinforcement
            //        //try
            //        //{
            //        //    var window = new AreaReinforcementCreatView(commandData);
            //        //    var result = window.ShowDialog();
            //        //    return result == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (System.Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //////CreateSharedParameter 共享参数方法 没成功 ，待深化测试
            //        //////创建并绑定共享参数,不存在则创建,绑定到墙体类别,不设置值，目标类别级别的绑定
            //        //CreateSharedParameter createSharedParameter = new CreateSharedParameter(commandData);
            //        //////SetSharedParameterCommand
            //        //////Revit 共享参数批量设置插件（VB.NET原始代码），主要功能：
            //        //////读取共享参数文件 - 从共享参数文件中获取名为"APIParameter"的参数定义
            //        //////筛选元素 - 获取所有非类型元素（实例元素）
            //        //////过滤墙体 - 只处理类别为"Walls"的元素
            //        //////批量设置参数 - 为所有墙元素设置共享参数值为"Hello Revit"
            //        //SetSharedParameterCommand setSharedParameterCommand = new SetSharedParameterCommand(commandData);

            //        ////PatternManagerView 缺导入窗体，方法执行细节有错误待细化
            //        //////Revit 图案样式应用插件，主要功能：
            //        //////填充图案管理 - 显示并应用填充图案(FillPattern)到表面或切割面
            //        //////线型图案管理 - 显示并应用线型图案(LinePattern)到网格线
            //        //////图案创建 - 支持创建简单填充图案、复杂填充图案和线型图案
            //        //try
            //        //{
            //        //    var window = new PatternManagerView(commandData);
            //        //    var result = window.ShowDialog();
            //        //    return result == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (System.Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //WallDimensionDemo给选择墙体加标注，逻辑基本无问题但没成功
            //        //Revit 墙体尺寸标注插件，主要功能：
            //        //选择墙体 - 用户选择一面或多面基础墙(Basic Wall)
            //        //分析分析模型 - 获取墙体的分析模型中的非垂直线段
            //        //创建尺寸标注 - 从墙体起点到终点创建尺寸标注
            //        //只支持2D视图 - 在3D视图或图纸视图中会提示错误
            //        //WallDimensionDemo wallDimensionDemo = new WallDimensionDemo(commandData);

            //        ////CreateBeamSystem有界面，基本完整，似乎不实用，有的底层GeometryUtil	几何工具（线条排序、共面检查）可参考，预览窗口实现逻辑
            //        ////Revit 梁系统创建插件，主要功能：
            //        ////从选中的梁构建闭合轮廓 - 用户选择首尾相连的梁，自动排序形成闭合多边形轮廓
            //        ////可视化预览 - 在窗口中显示轮廓的2D示意图，支持方向切换
            //        ////设置梁系统参数 - 通过属性网格配置布局规则、梁类型等
            //        ////创建梁系统 - 根据设置的参数自动生成Revit梁系统
            //        //try
            //        //{
            //        //    var transaction = new Transaction(commandData.Application.ActiveUIDocument.Document, "创建梁系统");
            //        //    var window = new RevitBeamSystemCreatorView(commandData);
            //        //    var result = window.ShowDialog();
            //        //    return result == true ? Result.Succeeded : Result.Cancelled;
            //        //}
            //        //catch (System.Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}            

            //        //AirHandlerCreator无界面，待重构看是否有需求。有几何和实体族建立逻辑流程可参考
            //        //Revit 空气处理单元(AHU)族创建插件，主要功能：
            //        //创建自定义机械族 - 在族编辑器中创建空气处理单元
            //        //构建复杂几何体 - 通过5个拉伸体组合形成设备外形（3个矩形拉伸 + 2个圆形拉伸）
            //        //添加连接件 - 创建4个系统连接器：
            //        //送风管连接器(Supply Air)
            //        //回风管连接器(Return Air)
            //        //供水管连接器(Supply Hydronic)
            //        //回水管连接器(Return Hydronic)
            //        //参数设置 - 设置连接器尺寸、流量、流向等参数
            //        //合并几何体 - 将所有拉伸体合并为单个实体
            //        //AirHandlerCreator airHandlerCreator = new AirHandlerCreator(commandData); 

            //        ////CompoundStructure无界面，待重构看是否有需求
            //        ////Revit 墙体复合结构创建插件，主要功能：
            //        ////为选中的墙体应用复合结构 - 创建多层墙体构造（饰面层、基层、结构层、膜层等）
            //        ////创建自定义材质 - 砖和混凝土材质，包含结构和热工属性
            //        ////分割墙体区域 - 在墙体中创建新的区域分区
            //        ////添加墙饰条和墙嵌条 - 在指定位置添加扫掠和凹槽
            //        ////设置复合结构参数 - 结构层索引、包络层、包裹参与等
            //        //WallCompoundStructureCommand wallCompound = new WallCompoundStructureCommand(commandData);

            //        //ChangesMonitor变更追踪器 - Revit元素变更监控 没啥使用可能，跳过

            //        //FormatStatusExtensions 待测试
            //        //Revit 文本注释格式批量转换插件，主要功能：
            //        //查找所有TextNote元素 - 遍历当前文档中的所有文本注释
            //        //检测大写格式状态 - 使用GetAllCapsStatus()判断是否已全大写
            //        //批量应用全大写格式 - 对未全大写的文本注释应用AllCaps格式
            //        //支持部分格式检测 - 可检测单个字符或字符范围的格式状态

            //        //////0428 官方代码测试
            //        //CancelSave逻辑已基本实现，但内部有个LogManager可以看一下思路与自己完成的是否一致。ds改写后变动很大。

            //        //Revit 结构边界条件编辑器插件，没啥使用可能，跳过
            //        //选择结构元素（柱、梁、墙、楼板等）
            //        //查看 / 编辑边界条件属性（固定、铰支、滚动支座、自定义）
            //        //支持三种边界条件类型：点、线、面
            //        //设置弹簧刚度（用户自定义状态）

            //        //BRepBuilder没啥使用可能，跳过

            //        //ParameterBindingBrowserWindow基本可用，难得
            //        ////Revit插件，用于浏览和查看文档中的参数绑定关系：
            //        ////获取参数绑定 - 从文档的ParameterBindings中获取所有参数绑定
            //        ////树形展示 - 以树形结构显示参数名称及其绑定的类别
            //        ////参数分类 - 展示每个参数绑定到哪些构件类别（如梁、楼板等）
            //        //try
            //        //{
            //        //    // 创建视图模型
            //        //    var viewModel = new ParameterBindingBrowserViewModel(commandData);
            //        //    // 创建并显示窗口
            //        //    var window = new ParameterBindingBrowserWindow
            //        //    {
            //        //        DataContext = viewModel
            //        //    };
            //        //    // 设置关闭回调
            //        //    viewModel.CloseAction = window.Close;
            //        //    // 显示窗口（非模态）
            //        //    window.Show();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //UniqueIdManagerWindow插件是否必要？
            //        ////翻改逻辑有问题，builtInParameter需单独处理
            //        ////Revit插件，用于为梁和楼板添加共享参数并管理唯一标识：
            //        ////添加共享参数 - 创建"Unique ID"共享参数，绑定到梁和楼板类别
            //        ////自动赋值 - 为每个构件生成GUID并写入参数
            //        ////显示参数值 - 在列表中显示选中构件的唯一ID
            //        ////查找定位 - 根据唯一ID在模型中定位构件
            //        //using (var transaction = new Transaction(commandData.Application.ActiveUIDocument.Document, "唯一ID管理"))
            //        //{
            //        //    transaction.Start();

            //        //    var viewModel = new UniqueIdManagerViewModel(commandData);
            //        //    var window = new UniqueIdManagerWindow { DataContext = viewModel };
            //        //    viewModel.CloseAction = window.Close;
            //        //    window.ShowDialog();
            //        //    transaction.Commit();
            //        //    return Result.Succeeded;
            //        //}

            //        //PipeCollisionResolver默认为自动执行，需要调整
            //        ////需要看一下早期叶的几何计算处理相关视频,需要学习实现使用的方法
            //        ////Revit插件，用于自动解决管道与结构构件（梁、风管等）的碰撞问题：
            //        ////碰撞检测 - 使用ReferenceIntersector检测管道与周围构件的交叉
            //        ////过滤碰撞对象 - 只关注管道、风管、结构框架
            //        ////分段处理 - 将碰撞区域分段，生成U形绕行路径
            //        ////自动绕行 - 创建偏移管道和弯头绕过障碍物
            //        //using (var transaction = new Transaction(commandData.Application.ActiveUIDocument.Document, "解决管道碰撞"))
            //        //{
            //        //    try
            //        //    {
            //        //        transaction.Start();
            //        //        var resolver = new PipeCollisionResolver(commandData);
            //        //        var resolvedCount = resolver.ResolveAllPipes();
            //        //        transaction.Commit();
            //        //        TaskDialog.Show("完成", $"共处理了 {resolvedCount} 条管道的碰撞问题");
            //        //        return Result.Succeeded;
            //        //    }
            //        //    catch (Exception ex)
            //        //    {
            //        //        transaction.RollBack();
            //        //        message = ex.Message;
            //        //        return Result.Failed;
            //        //    }
            //        //}

            //        //AutoUpdate功能已实现在记录工作时间
            //        //Revit外部应用程序，用于监控文档打开事件并自动修改项目信息：
            //        //事件注册 - 注册DocumentOpened事件
            //        //日志记录 - 记录事件参数和操作结果
            //        //自动修改 - 当文档打开时自动修改项目地址信息
            //        //异常处理 - 跳过族文档，处理修改失败的情况

            //        //AutoTagRoomsWindow可以借鉴RoomEntity的思路，加标记相比系统级别自动没想出太多优点。
            //        ////Revit插件，用于自动为房间添加标记：
            //        ////选择楼层 - 选择需要添加房间标记的楼层
            //        ////选择标记类型 - 选择使用的房间标记类型
            //        ////显示房间列表 - 展示该楼层所有房间及已有标记数量
            //        ////自动标记 - 为所有未标记房间自动添加标记
            //        //var viewModel = new AutoTagRoomsViewModel(commandData);
            //        //var window = new AutoTagRoomsWindow { DataContext = viewModel };
            //        //viewModel.CloseAction = window.Close;
            //        //window.ShowDialog();

            //        //PrintMonitorWindow 比较复杂，没啥实用性，只实现了界面
            //        ////Revit外部应用程序，用于监控视图打印事件并在打印时添加水印：
            //        ////事件注册 - 注册ViewPrinting和ViewPrinted事件
            //        ////打印前处理 - 在视图上创建带打印信息的文字注释
            //        ////打印后清理 - 删除添加的文字注释
            //        ////日志记录 - 记录事件参数和打印信息到日志文件
            //        //// 创建监控窗口（可选，显示在Revit中）
            //        //var viewModel = new PrintMonitorViewModel();
            //        //var window = new PrintMonitorWindow { DataContext = viewModel };
            //        //window.ShowDialog();
            //        //return Result.Succeeded;

            //        //DuctSystemWindow有点意思的功能，可以考虑细化按区域布置，风管尺寸变径、分叉如何考虑，要改为非模态调用
            //        ////Revit插件，用于自动创建空调风管系统：
            //        ////连接设备 - 将1个送风设备和2个末端设备用风管连接
            //        ////智能路径规划 - 自动计算最优的风管布置路径
            //        ////创建管件 - 自动添加弯头、三通等管件
            //        ////系统日志 - 记录创建的风管系统详细信息
            //        //var viewModel = new DuctSystemViewModel(commandData);
            //        //var window = new DuctSystemWindow { DataContext = viewModel };
            //        //viewModel.CloseAction = window.Close;
            //        //window.ShowDialog();

            //        //AddParameterWindow 待测试
            //        //Revit插件，用于批量向族文件添加参数：
            //        ////单文件模式 - 向当前打开的族文档添加参数
            //        ////批量模式 - 遍历文件夹中的所有族文件，批量添加参数
            //        ////参数来源 - 从文本文件读取参数定义（支持族参数和共享参数）
            //        ////参数格式 - 名称、分组、类型、实例 / 类型参数
            //        //var viewModel = new AddParameterViewModel(commandData);
            //        //var window = new AddParameterWindow { DataContext = viewModel };
            //        //viewModel.CloseAction = window.Close;
            //        //window.ShowDialog();
            //        ////// 批量模式入口（可复用同一个ViewModel，通过参数区分）
            //        ////[Transaction(TransactionMode.Manual)]
            //        ////    public class AddParameterToFamilies : IExternalCommand
            //        ////{
            //        ////    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
            //        ////    {
            //        ////        var viewModel = new AddParameterViewModel(commandData);
            //        ////        viewModel.IsBatchMode = true;
            //        ////        var window = new AddParameterWindow { DataContext = viewModel };
            //        ////        viewModel.CloseAction = window.Close;
            //        ////        window.ShowDialog();
            //        ////        return Result.Succeeded;
            //        ////    }
            //        ////}

            //        //AutoJoinWindow界面和代码完整，但似乎没有实际执行，选择后未识别到符合条件的构件
            //        ////这是一个Revit插件，用于自动连接重叠的几何形体（如体量、通用模型）：
            //        ////检测重叠 - 通过几何相交测试判断两个实体是否重叠
            //        ////查找重叠组 - 递归查找所有相互重叠的构件集合
            //        ////合并几何 - 使用CombineElements将重叠的几何合并为一个整体
            //        ////两种模式 - 支持选中构件合并或全文档自动合并
            //        //var viewModel = new AutoJoinViewModel(commandData);
            //        //var window = new AutoJoinWindow { DataContext = viewModel };
            //        //viewModel.CloseAction = window.Close;
            //        //window.ShowDialog();

            //        //AreaReinforcementParameterWindow WPF xaml语法存在问题
            //        ///Revit插件，用于编辑面积配筋(AreaReinforcement)的参数：
            //        //支持两种构件类型 - 墙体面积配筋(Wall)和楼板面积配筋(Floor)
            //        //参数分类管理 - 按图层分类（外部 / 内部、顶部 / 底部、主向 / 次向）
            //        //动态数据源 - 从当前项目获取钢筋类型和弯钩类型列表
            //        //属性网格编辑 - 使用PropertyGrid控件进行参数编辑
            //        //var selectedIds = commandData.Application.ActiveUIDocument.Selection.GetElementIds();
            //        //// 验证是否选中构件
            //        //if (selectedIds.Count != 1)
            //        //{
            //        //    message = "请只选择一个面积配筋构件";
            //        //    return Result.Failed;
            //        //}
            //        //var element = doc.GetElement(selectedIds.First());
            //        //var areaRein = element as AreaReinforcement;
            //        //if (areaRein == null)
            //        //{
            //        //    message = "请选择一个面积配筋构件";
            //        //    return Result.Failed;
            //        //}
            //        //var service = new AreaReinforcementParameterService(commandData);
            //        //// 验证项目中是否有钢筋类型和弯钩类型
            //        //if (!service.HasRequiredTypes)
            //        //{
            //        //    message = "当前项目中缺少钢筋类型或弯钩类型定义";
            //        //    return Result.Failed;
            //        //}
            //        //var viewModel = new AreaReinforcementParameterViewModel(commandData, areaRein);
            //        //var window = new AreaReinforcementParameterWindow { DataContext = viewModel };
            //        //viewModel.CloseAction = window.Close;
            //        //window.ShowDialog();

            //        //AreaReinforcementWindow
            //        ////Revit插件，用于处理面积配筋(AreaReinforcement)的显示和弯钩设置：
            //        ////验证选择 - 检查用户是否只选择了一个矩形面积配筋
            //        ////关闭图层 - 关闭除主方向层以外的所有钢筋层
            //        ////移除弯钩 - 移除主要方向边界曲线上的弯钩
            //        ////显示结果 - 通过对话框告知用户操作结果
            //        //var selectedIds = commandData.Application.ActiveUIDocument.Selection.GetElementIds().ToList();
            //        //// 验证是否选中了构件
            //        //if (!selectedIds.Any())
            //        //{
            //        //    TaskDialog.Show("提示", "请至少选择一个面积配筋");
            //        //    return Result.Cancelled;
            //        //}
            //        //// 创建视图模型
            //        //var viewModel = new AreaReinforcementViewModel(commandData, selectedIds);
            //        //var window = new AreaReinforcementWindow { DataContext = viewModel };
            //        //viewModel.CloseAction = window.Close;
            //        //window.ShowDialog();
            //        //// 显示操作结果
            //        //if (viewModel.OperationSucceeded)
            //        //{
            //        //    TaskDialog.Show("成功", viewModel.ResultMessage);
            //        //    return Result.Succeeded;
            //        //}
            //        //message = viewModel.ErrorMessage;

            //        //ExportToExcelWindow 载入构件存在崩溃问题，未涉及到导出环境
            //        ////VB转Revit插件，用于将项目中所有构件按类别分组导出到Excel：
            //        ////收集所有非类型构件 - 过滤掉ElementType，只保留实例构件
            //        ////按Category分组 - 将相同类别的构件归类
            //        ////提取公共属性 - 找出同类构件共有的参数
            //        ////导出到Excel - 每个类别创建一个工作表，列出构件ID和所有公共参数值
            //        //try
            //        //{
            //        //    // 创建视图模型并传入当前文档
            //        //    var viewModel = new ExportToExcelViewModel(commandData, doc);
            //        //    var window = new ExportToExcelWindow { DataContext = viewModel };
            //        //    // 设置关闭回调
            //        //    viewModel.CloseAction = window.Close;
            //        //    window.ShowDialog();
            //        //    return Result.Succeeded;
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    message = ex.Message;
            //        //    return Result.Failed;
            //        //}

            //        //AnalyticalSupportWindow
            //        ////Revit插件，用于显示选中构件的分析模型支撑信息：
            //        ////获取选中构件 - 从Revit当前选择集中获取所有构件
            //        ////提取分析模型 - 获取每个构件的AnalyticalModel
            //        ////判断支撑状态 - 通过IsElementFullySupported()判断是否完全支撑
            //        ////获取支撑类型 - 调用GetAnalyticalModelSupports()获取支撑详细信息
            //        ////分类显示 - 在表格中显示构件ID、类型名称、支撑类型、备注说明
            //        //// 获取当前选中的构件ID集合
            //        //List<ElementId> selectedIds = commandData.Application.ActiveUIDocument.Selection.GetElementIds().ToList();
            //        //// 如果没有选中任何构件，提示用户
            //        //if (!selectedIds.Any())
            //        //{
            //        //    TaskDialog.Show("提示", "请至少选择一个构件");
            //        //    return Result.Cancelled;
            //        //}
            //        //// 创建视图模型并传入选中的构件数据
            //        //var viewModel = new AnalyticalSupportViewModel(commandData, selectedIds);
            //        //var window = new AnalyticalSupportWindow { DataContext = viewModel };
            //        //window.ShowDialog();

            //        ////0427 官方代码测试
            //        //ZoneEditorMainWindow 待测试
            //        ////Revit插件，用于管理空间(Space)和区域(Zone)，主要功能包括：
            //        ////切换楼层(Level) - 不同楼层显示不同的空间和区域
            //        ////创建空间(Create Spaces) - 在当前楼层自动创建所有封闭区域的空间
            //        ////创建区域(Create Zone) - 在当前楼层创建新区域
            //        ////编辑区域(Edit Zone) - 将空间添加到区域或从区域移除
            //using (var trans = new Transaction(doc, "AddSpaceAndZone"))
            //{
            //    trans.Start();
            //    var viewModel = new ZoneEditorMainViewModel(commandData);
            //    var window = new ZoneEditorMainWindow { DataContext = viewModel };
            //    var result = window.ShowDialog() == true;
            //    if (result) trans.Commit();
            //    else trans.RollBack();
            //    return result ? Result.Succeeded : Result.Cancelled;
            //}

            //        //AllViewsWindow 待测试
            //        ////读取视图放到图纸上
            //        //var viewModel = new MainViewModel(doc);
            //        //var window = new AllViewsWindow { DataContext = viewModel };
            //        //return window.ShowDialog() == true ? Result.Succeeded : Result.Cancelled;

            return Result.Succeeded;
        }

    }
}
