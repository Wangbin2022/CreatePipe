using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using CreatePipe.filter;
using CreatePipe.Form;
using CreatePipe.OfficalSamples;
using CreatePipe.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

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

            ////1220 线性平行标注（墙近面标注）.OK
            //Reference ref1 = uiDoc.Selection.PickObject(ObjectType.Element, new GridFilter(), "请选择轴网");
            //Grid grid = doc.GetElement(ref1) as Grid;
            //Reference ref2 = uiDoc.Selection.PickObject(ObjectType.Element, new filterWallClass(), "请选择墙");
            //Wall wall = doc.GetElement(ref2) as Wall;
            //if (!(grid?.Curve is Line gridLine) ||
            //    !(wall?.Location is LocationCurve locCurve) ||
            //    !(locCurve.Curve is Line wallLine))
            //{
            //    TaskDialog.Show("错误", "请选择直线轴网和直线墙。");
            //    return Result.Failed;
            //}
            //// 获取墙的内外侧面引用，并选取离轴线最近的一侧。
            //IList<Reference> sideRefs = HostObjectUtils.GetSideFaces(wall, ShellLayerType.Exterior);
            //IList<Reference> interiorRefs = HostObjectUtils.GetSideFaces(wall, ShellLayerType.Interior);
            //Reference nearestWallFaceRef = null;
            //double nearestDistance = double.MaxValue;
            //foreach (Reference faceRef in sideRefs.Concat(interiorRefs))
            //{
            //    PlanarFace face = wall.GetGeometryObjectFromReference(faceRef) as PlanarFace;
            //    if (face == null) continue;
            //    IntersectionResult projection = gridLine.Project(face.Origin);
            //    if (projection == null) continue;
            //    double distance = face.Origin.DistanceTo(projection.XYZPoint);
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
            //// 确认墙与轴网在当前视图中平行。
            //XYZ viewNormal = activeView.ViewDirection.Normalize();
            //XYZ wallDir = wallLine.Direction.Normalize();
            //XYZ gridDir = gridLine.Direction.Normalize();
            //if (wallDir.CrossProduct(gridDir).DotProduct(viewNormal) is double cross &&
            //    Math.Abs(cross) > 1e-6)
            //{
            //    TaskDialog.Show("错误", "所选墙与轴网在当前视图中不平行。");
            //    return Result.Failed;
            //}
            //// 尺寸线垂直于墙和轴网，并经过最近侧墙面的中心点。
            //XYZ dimDir = wallDir.CrossProduct(viewNormal);
            //if (dimDir.IsZeroLength())
            //{
            //    TaskDialog.Show("错误", "当前视图方向无法创建该标注。");
            //    return Result.Failed;
            //}
            //dimDir = dimDir.Normalize();
            //PlanarFace nearestFace =
            //    wall.GetGeometryObjectFromReference(nearestWallFaceRef) as PlanarFace;
            //// ref2 是选择墙时 PickObject 返回的 Reference
            //XYZ pickedPoint = ref2.GlobalPoint;
            //// 将点击点投影到最近的墙侧面
            //XYZ faceNormal = nearestFace.FaceNormal.Normalize();
            //XYZ facePoint = pickedPoint.Subtract(
            //    faceNormal.Multiply(
            //        pickedPoint.Subtract(nearestFace.Origin).DotProduct(faceNormal)));
            //// 偏移量只控制尺寸线离墙侧面的距离，单位为英尺
            //double offset = 1.0;
            //XYZ dimStart = facePoint.Add(dimDir.Multiply(offset));
            //Line newLine = Line.CreateUnbound(dimStart, dimDir);
            //ReferenceArray arrRefs = new ReferenceArray();
            //arrRefs.Append(ref1);                 // 轴网引用
            //arrRefs.Append(nearestWallFaceRef);  // 最近侧墙面引用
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
            ////例程结束

            //////1220 线性平行标注（墙中线标注）.OK
            //Reference ref1 = uiDoc.Selection.PickObject(ObjectType.Element, new GridFilter(), "请选择轴网");
            //Grid grid = doc.GetElement(ref1) as Grid;
            //Reference ref2 = uiDoc.Selection.PickObject(ObjectType.Element, new filterWallClass(), "请选择墙实例");
            //Element wallElem = doc.GetElement(ref2) as Element;
            //LocationCurve locCurve = wallElem.Location as LocationCurve;
            //Line wallLine = locCurve?.Curve as Line;
            //ReferenceArray arrRefs = new ReferenceArray();
            //arrRefs.Append(ref1);
            //arrRefs.Append(ref2);
            //// 3. 构造垂直于墙/轴网的标注线
            //XYZ wallDir = (wallLine.GetEndPoint(1) - wallLine.GetEndPoint(0)).Normalize();
            //XYZ dimDir = wallDir.CrossProduct(activeView.ViewDirection);
            //if (dimDir.IsZeroLength())
            //{
            //    TaskDialog.Show("错误", "当前视图方向无法创建该标注。");
            //    return Result.Failed;
            //}
            //dimDir = dimDir.Normalize();
            //XYZ p1 = wallLine.GetEndPoint(0);
            //XYZ p2 = wallLine.GetEndPoint(1);
            //XYZ mid = p1.Add(p2).Multiply(0.5);
            //// 沿法向偏移一点，避免标注线与墙线重合
            //XYZ dimStart = mid.Add(dimDir.Multiply(3.0));
            //// 注意：CreateUnbound 第二个参数是方向向量
            //Line newLine = Line.CreateUnbound(dimStart, dimDir);
            //using (Transaction tx = new Transaction(doc, "轴网与墙平行标注"))
            //{
            //    tx.Start();
            //    ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
            //    DimensionType defaultDimType = doc.GetElement(defaultDimTypeId) as DimensionType;
            //    if (defaultDimType != null)
            //        doc.Create.NewDimension(doc.ActiveView, newLine, arrRefs, defaultDimType);
            //    else
            //        doc.Create.NewDimension(doc.ActiveView, newLine, arrRefs);
            //    tx.Commit();
            //}
            ////例程结束

            //1221 改两点标注思路
            // 1. 只在平面视图执行
            if (!(activeView is ViewPlan))
            {
                TaskDialog.Show("提示", "请在平面视图中执行。");
                return Result.Cancelled;
            }

            Reference r1, r2;
            try
            {
                r1 = uiDoc.Selection.PickObject(ObjectType.Element, "选择族实例");
                r2 = uiDoc.Selection.PickObject(ObjectType.Element, "选择轴网");
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                return Result.Cancelled;
            }

            FamilyInstance fi = doc.GetElement(r1.ElementId) as FamilyInstance;
            Grid grid = doc.GetElement(r2.ElementId) as Grid;

            if (fi == null || grid == null)
            {
                TaskDialog.Show("错误", "请选择一个族实例和一根轴网。");
                return Result.Failed;
            }

            Line gridCurve = grid.Curve as Line;
            if (gridCurve == null)
            {
                TaskDialog.Show("错误", "仅支持直线轴网。");
                return Result.Failed;
            }

            // 2. 取族实例中心点
            XYZ center;
            if (fi.Location is LocationPoint lp)
            {
                center = lp.Point;
            }
            else if (fi.Location is LocationCurve lc)
            {
                center = lc.Curve.Evaluate(0.5, true);
            }
            else
            {
                BoundingBoxXYZ bb = fi.get_BoundingBox(activeView);
                if (bb == null)
                {
                    TaskDialog.Show("错误", "无法获取族实例中心点。");
                    return Result.Failed;
                }
                center = bb.Min.Add(bb.Max).Multiply(0.5);
            }

            XYZ viewDir = activeView.ViewDirection.Normalize();

            // 把点投影到当前平面视图的视图平面
            XYZ center2d = center.Subtract(
                viewDir.Multiply(center.Subtract(activeView.Origin).DotProduct(viewDir)));

            XYZ g0 = gridCurve.GetEndPoint(0);
            XYZ g1 = gridCurve.GetEndPoint(1);

            g0 = g0.Subtract(viewDir.Multiply(g0.Subtract(activeView.Origin).DotProduct(viewDir)));
            g1 = g1.Subtract(viewDir.Multiply(g1.Subtract(activeView.Origin).DotProduct(viewDir)));

            XYZ gridDir = g1.Subtract(g0).Normalize();
            if (gridDir.GetLength() < 1e-6)
            {
                TaskDialog.Show("错误", "轴网在当前视图平面内投影长度为零。");
                return Result.Failed;
            }

            // 3. center 投影到轴网投影直线，得到垂足
            double t = center2d.Subtract(g0).DotProduct(gridDir);
            XYZ foot = g0.Add(gridDir.Multiply(t));

            double distance = center2d.DistanceTo(foot);
            if (distance < 1e-6)
            {
                TaskDialog.Show("提示", "族实例中心已在轴线上，距离为 0。");
                return Result.Failed;
            }

            // 尺寸线方向：中心点 -> 垂足，垂直于轴网且在视图平面内
            XYZ dimDir = foot.Subtract(center2d).Normalize();

            // 两条辅助线：均平行于轴网，一条过中心点，一条过垂足
            double ext = 1.0; // 辅助线半长，英尺，约 304.8 mm，可按需要调整
            Line auxLine1 = Line.CreateBound(
                center2d.Subtract(gridDir.Multiply(ext)),
                center2d.Add(gridDir.Multiply(ext)));

            Line auxLine2 = Line.CreateBound(
                foot.Subtract(gridDir.Multiply(ext)),
                foot.Add(gridDir.Multiply(ext)));

            // 尺寸线通过中心点和垂足
            Line dimLine = Line.CreateUnbound(center2d, dimDir);

            using (Transaction tx = new Transaction(doc, "标注族实例中心到轴网距离"))
            {
                tx.Start();

                // 4. 在视图平面创建 SketchPlane 和两条辅助 ModelCurve
                Plane plane = Plane.CreateByNormalAndOrigin(viewDir, activeView.Origin);
                SketchPlane skPlane = SketchPlane.Create(doc, plane);

                ModelCurve mc1 = doc.Create.NewModelCurve(auxLine1, skPlane);
                ModelCurve mc2 = doc.Create.NewModelCurve(auxLine2, skPlane);

                Reference ref1 = mc1.GeometryCurve.Reference;
                Reference ref2 = mc2.GeometryCurve.Reference;

                if (ref1 == null || ref2 == null)
                {
                    tx.RollBack();
                    TaskDialog.Show("错误", "无法获取辅助模型线的有效引用。");
                    return Result.Failed;
                }

                // 5. 校验两条辅助线均与轴网平面投影平行
                XYZ d1 = mc1.GeometryCurve.GetEndPoint(1)
                    .Subtract(mc1.GeometryCurve.GetEndPoint(0)).Normalize();
                XYZ d2 = mc2.GeometryCurve.GetEndPoint(1)
                    .Subtract(mc2.GeometryCurve.GetEndPoint(0)).Normalize();

                const double tol = 1e-6;
                if (d1.CrossProduct(gridDir).GetLength() > tol ||
                    d2.CrossProduct(gridDir).GetLength() > tol)
                {
                    tx.RollBack();
                    TaskDialog.Show("错误", "辅助线与轴网不平行，已取消标注。");
                    return Result.Failed;
                }

                // 第二条辅助线过垂足，而垂足在轴网投影线上，
                // 故第二条辅助线与轴网在视图平面内重合；
                // 两条辅助线平行，满足 NewDimension 的参照条件。
                ReferenceArray ra = new ReferenceArray();
                ra.Append(ref1);
                ra.Append(ref2);

                if (ra.Size < 2)
                {
                    tx.RollBack();
                    TaskDialog.Show("错误", "有效引用不足两个。");
                    return Result.Failed;
                }

                ElementId typeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
                DimensionType dimType = doc.GetElement(typeId) as DimensionType;

                Dimension dim;
                if (dimType != null)
                    dim = doc.Create.NewDimension(activeView, dimLine, ra, dimType);
                else
                    dim = doc.Create.NewDimension(activeView, dimLine, ra);

                tx.Commit();

                double mm = dim.Value.Value * 304.8;
                TaskDialog.Show("成功", $"标注值：{mm:F1} mm");
            }
            //两点固定演示代码OK
            //XYZ viewDir = activeView.ViewDirection.Normalize();
            //// 1. 定义两条相互平行的辅助线
            ////    方向取视图的水平方向（X），两条线在 Y 方向错开
            //XYZ lineDir = new XYZ(1, 0, 0);
            //if (lineDir.CrossProduct(viewDir).GetLength() < 1e-6)
            //{
            //    // 如果 X 方向与视图法向平行，换 Y 方向
            //    lineDir = new XYZ(0, 1, 0);
            //}
            //double yOffset1 = 0;
            //double yOffset2 = 5000.0 / 304.8; // 5000 mm 转英尺
            //Line line1 = Line.CreateBound(new XYZ(0, yOffset1, 0), new XYZ(lineDir.X * 10, yOffset1, 0));
            //Line line2 = Line.CreateBound(new XYZ(0, yOffset2, 0), new XYZ(lineDir.X * 10, yOffset2, 0));
            //using (Transaction tx = new Transaction(doc, "演示线性标注"))
            //{
            //    tx.Start();
            //    // 2. 为两条线创建 SketchPlane（使用视图平面）
            //    Plane plane = Plane.CreateByNormalAndOrigin(viewDir, XYZ.Zero);
            //    SketchPlane skPlane = SketchPlane.Create(doc, plane);
            //    ModelCurve mc1 = doc.Create.NewModelCurve(line1, skPlane);
            //    ModelCurve mc2 = doc.Create.NewModelCurve(line2, skPlane);
            //    // 3. 取两条线的“整线引用”
            //    Reference ref1 = mc1.GeometryCurve.Reference;
            //    Reference ref2 = mc2.GeometryCurve.Reference;
            //    if (ref1 == null || ref2 == null)
            //    {
            //        TaskDialog.Show("错误", "无法获取模型线的有效引用。");
            //        tx.RollBack();
            //        return Result.Failed;
            //    }
            //    ReferenceArray ra = new ReferenceArray();
            //    ra.Append(ref1);
            //    ra.Append(ref2);
            //    // 4. 构造尺寸线：方向垂直于 lineDir，且位于视图平面内
            //    XYZ dimDir = lineDir.CrossProduct(viewDir).Normalize();
            //    // 取两线中点为尺寸线起点
            //    XYZ midPoint = new XYZ(5, (yOffset1 + yOffset2) / 2, 0);
            //    Line dimLine = Line.CreateUnbound(midPoint, dimDir);
            //    // 5. 创建标注
            //    Dimension dim = doc.Create.NewDimension(activeView, dimLine, ra);
            //    tx.Commit();
            //    TaskDialog.Show("成功", $"标注已创建，ID: {dim.Id}，值: {dim.Value}");
            //}

            ////////1220 单标部分可行
            //Reference r1, r2;
            //try
            //{
            //    r1 = uiDoc.Selection.PickObject(ObjectType.Element, new FamilyInstanceFilterClass(), "选择构件");
            //    r2 = uiDoc.Selection.PickObject(ObjectType.Element, new GridFilter(), "选择轴线");
            //}
            //catch (Autodesk.Revit.Exceptions.OperationCanceledException) { return Result.Cancelled; }
            //FamilyInstance fi = doc.GetElement(r1.ElementId) as FamilyInstance;
            //Grid grid = doc.GetElement(r2.ElementId) as Grid;
            //if (fi == null || grid == null) return Result.Cancelled;
            //LocationPoint lp = fi.Location as LocationPoint;
            ////// 引用：族的中心(左/右)参照面 + 轴网引用
            //IList<Reference> fiRefs = fi.GetReferences(FamilyInstanceReferenceType.CenterLeftRight);
            //Reference fiRef = (fiRefs != null && fiRefs.Count > 0) ? fiRefs[0] : new Reference(fi);
            ////TaskDialog.Show("tt", fiRefs.Count.ToString());
            ////改从get geometry取位置点的参考?


            //Reference gridRef = new Reference(grid);

            //ReferenceArray ra = new ReferenceArray();
            //ra.Append(fiRef);
            //ra.Append(gridRef);
            //// 标注线 = 构件点 → 轴线垂足（垂直于轴线，即最短距离方向）

            //if (lp == null) { TaskDialog.Show("标注", "构件非点定位"); return Result.Failed; }
            //XYZ p = new XYZ(lp.Point.X, lp.Point.Y, 0);
            //IntersectionResult ir = grid.Curve.Project(p);
            //if (ir == null) { TaskDialog.Show("标注", "无法投影到轴线"); return Result.Failed; }
            //XYZ foot = ir.XYZPoint;
            //XYZ q = new XYZ(foot.X, foot.Y, 0);
            //if (p.DistanceTo(q) < 1e-6)
            //{ TaskDialog.Show("标注", "构件已在轴线上，距离为 0"); return Result.Failed; }
            //Line dimLine = Line.CreateBound(p, q);
            //using (Transaction t = new Transaction(doc, "标注构件到轴线距离"))
            //{
            //    t.Start();
            //    //Dimension dim = doc.Create.NewDimension(activeView, dimLine, ra);
            //    ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
            //    DimensionType defaultDimType = doc.GetElement(defaultDimTypeId) as DimensionType;
            //    if (defaultDimType != null)
            //        doc.Create.NewDimension(doc.ActiveView, dimLine, ra, defaultDimType);
            //    else
            //        doc.Create.NewDimension(doc.ActiveView, dimLine, ra);
            //    t.Commit();
            //}

            //以下不可用
            //Reference ref1 = uiDoc.Selection.PickObject(ObjectType.Element, new GridFilter(), "请选择轴网");
            //var grid = doc.GetElement(ref1) as Grid;
            //Reference ref2 = uiDoc.Selection.PickObject(ObjectType.Element, new FamilyInstanceFilterClass(), "请选择实例");
            //var familyInstance = doc.GetElement(ref2) as FamilyInstance;
            //// 1. 取 Grid 的引用：直接用 Curve.Reference
            //Reference gridRef = grid.Curve.Reference;
            //// 2. 取 FamilyInstance 的引用：用中心参考面（左右/前后）
            //Reference fiRef = familyInstance
            //    .GetReferences(FamilyInstanceReferenceType.CenterLeftRight)
            //    .FirstOrDefault();
            //if (gridRef == null || fiRef == null) return Result.Failed;
            //// 3. 组装 ReferenceArray
            //ReferenceArray refArray = new ReferenceArray();
            //refArray.Append(gridRef);
            //refArray.Append(fiRef);

            //// 4. 取构件定位点，Z 置 0，与轴网基准对齐
            //if (familyInstance.Location is LocationPoint locPoint2)
            //{
            //    XYZ p = locPoint2.Point;
            //    XYZ selPoint = new XYZ(p.X, p.Y, 0);
            //    // 5. 将轴网线无界化，求 selPoint 在轴网上的投影点
            //    Line gridLine = grid.Curve as Line;
            //    gridLine.MakeUnbound();
            //    XYZ projPoint = gridLine.Project(selPoint).XYZPoint;
            //    // 6. 尺寸线方向 = 投影点 → 构件点，即法向；起点用 selPoint
            //    XYZ dir = (projPoint - selPoint).Normalize();
            //    Line dimLine = Line.CreateUnbound(selPoint, dir);
            //    // 7. 创建标注
            //    using (Transaction tx = new Transaction(doc, "标注轴网与构件"))
            //    {
            //        tx.Start();
            //        doc.Create.NewDimension(doc.ActiveView, dimLine, refArray);
            //        tx.Commit();
            //    }
            //}


            //using (Transaction tx = new Transaction(doc, "标注轴网与构件"))
            //{
            //    tx.Start();
            //    // 假设已在事务中，且 activeView 是支持线性标注的视图。
            //    FamilyInstance fi = doc.GetElement(
            //    uiDoc.Selection.PickObject(ObjectType.Element, new FamilyInstanceFilterClass(), "选择族实例")) as FamilyInstance;
            //    Grid grid = doc.GetElement(
            //        uiDoc.Selection.PickObject(ObjectType.Element, new GridFilter(), "请选择轴网")) as Grid;
            //    if (fi == null || grid == null || !(fi.Location is LocationPoint loc) ||
            //        !(grid.Curve is Line gridLine))
            //    {
            //        throw new InvalidOperationException("请选择有点定位的族实例和直线轴网。");
            //    }
            //    // 取得族实例的中心左右参考；若族未定义该参考，需改用族中可标注的几何 Reference。
            //    IList<Reference> familyRefs =
            //        fi.GetReferences(FamilyInstanceReferenceType.CenterLeftRight);

            //    if (familyRefs == null || familyRefs.Count == 0)
            //        throw new InvalidOperationException("族实例没有可用的中心参考。");

            //    // 求族插入点到轴线的最近点，作为尺寸线经过点。
            //    XYZ point = loc.Point;
            //    XYZ projectedPoint = gridLine.Project(point)?.XYZPoint;
            //    if (projectedPoint == null)
            //        throw new InvalidOperationException("无法将族实例定位点投影到轴线。");
            //    XYZ direction = projectedPoint - point;
            //    if (direction.GetLength() < 1e-9)
            //        throw new InvalidOperationException("族实例定位点位于轴线上，无法确定尺寸方向。");
            //    //Line dimensionLine = Line.CreateUnbound(point, direction.Normalize());
            //    ReferenceArray references = new ReferenceArray();
            //    references.Append(grid.Curve.Reference);
            //    references.Append(familyRefs[0]);
            //    //加长尺寸线，并统一到构件所在 Z 平面，确保与两个引用都能关联
            //    XYZ dimLineStart = new XYZ(point.X, point.Y, 0);
            //    XYZ dimLineEnd = new XYZ(
            //        point.X + direction.X * 100.0,
            //        point.Y + direction.Y * 100.0,
            //        0);
            //    Line dimensionLine = Line.CreateUnbound(dimLineStart, dimLineEnd);
            //    ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
            //    DimensionType defaultDimType = doc.GetElement(defaultDimTypeId) as DimensionType;
            //    if (defaultDimType != null)
            //        doc.Create.NewDimension(activeView, dimensionLine, references, defaultDimType);
            //    //doc.Create.NewDimension(activeView, dimensionLine, references);
            //    tx.Commit();
            //}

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

            //////1216 批量最大化所有标高（Level）的三维范围,轴号可见性
            //using (Transaction tx = new Transaction(doc, "调整轴网标高3D范围"))
            //{
            //    tx.Start();
            //    var levels = new FilteredElementCollector(doc).OfClass(typeof(Level)).Cast<Level>().ToList();
            //    var grids = new FilteredElementCollector(doc).OfClass(typeof(Grid)).Cast<Grid>().ToList();
            //    foreach (Level level in levels)
            //    {
            //        level.Maximize3DExtents();
            //    }
            //    foreach (Grid grid in grids)
            //    {
            //        grid.Maximize3DExtents();
            //    }
            //    tx.Commit();
            //}

            ////1215 随机轴号
            //IList<Reference> references;
            //try
            //{
            //    references = uiDoc.Selection.PickObjects(ObjectType.Element, new GridFilter(), "请选择要清理轴号的多个轴网");
            //    if (references == null || references.Count == 0) return Result.Cancelled;
            //    var grids = references.Select(reference => doc.GetElement(reference)).OfType<Grid>().DistinctBy(grid => grid.Id).ToList();
            //    if (grids.Count == 0)
            //    {
            //        TaskDialog.Show("清理轴号", "没有选中有效的轴网。");
            //        return Result.Cancelled;
            //    }
            //    using (Transaction transaction = new Transaction(doc, "清理轴号"))
            //    {
            //        transaction.Start();
            //        foreach (Grid grid in grids)
            //        {
            //            // 使用不带连字符的随机 GUID 作为临时轴号
            //            grid.Name = Guid.NewGuid().ToString("N");
            //        }
            //        transaction.Commit();
            //    }
            //    TaskDialog.Show("清理轴号", $"已清理 {grids.Count} 个轴网名称。");
            //}
            //catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            //{
            //    return Result.Cancelled;
            //}




            ////1214 轴网标注
            //// 仅允许在平面或天花板平面视图中执行
            //if (activeView.ViewType != ViewType.FloorPlan && activeView.ViewType != ViewType.CeilingPlan && activeView.ViewType != ViewType.EngineeringPlan)
            //{
            //    TaskDialog.Show("错误", "请在平面视图中运行此命令！");
            //    return Result.Failed;
            //}
            ////1215 传统轴网标注测试 
            ////IList<Reference> selectedRefs = uiDoc.Selection.PickObjects(ObjectType.Element, new GridFilter(), "请框选需要标注的轴网（支持框选水平和竖直轴线）");
            ////if (selectedRefs.Count < 2) return Result.Cancelled;
            //////// 提取轴线对象，仅处理直线型轴线
            ////List<Grid> grids = selectedRefs.Select(r => doc.GetElement(r) as Grid).Where(g => g != null && g.Curve is Line).ToList();
            //////要先检验轴网之间全部平行，自动排除

            //IList<Reference> selectedRefs = uiDoc.Selection.PickObjects(ObjectType.Element, new GridFilter(), "请框选需要标注的轴网（支持框选水平和竖直轴线）");
            //if (selectedRefs == null || selectedRefs.Count < 2) return Result.Cancelled;
            //// 保存有效直线轴网及对应的原始 Reference
            //var straightGridRefs = new List<(Reference Ref, Grid Grid, Line Line)>();
            //int nonStraightRefCount = 0;
            //foreach (Reference reference in selectedRefs)
            //{
            //    Grid grid = doc.GetElement(reference) as Grid;
            //    if (grid?.Curve is Line line)
            //    {
            //        straightGridRefs.Add((reference, grid, line));
            //    }
            //    else
            //    {
            //        // 包括无法解析为 Grid 的 Reference，以及圆弧等非直线轴网
            //        nonStraightRefCount++;
            //    }
            //}
            //if (straightGridRefs.Count == 0)
            //{
            //    TaskDialog.Show("轴网筛选结果", $"未找到可用于标注的直线轴网。\n排除非直线或无效轴网：{nonStraightRefCount} 个。");
            //    return Result.Cancelled;
            //}
            //// 找出与其他直线平行数量最多的基准线。
            //// 与基准线方向平行的轴网组成保留组。
            //// 数量相同时保留 selectedRefs 中较早出现的基准线对应组。
            //List<(Reference Ref, Grid Grid, Line Line)> retainedGridRefs = null;
            //int maxParallelCount = 0;
            //foreach (var candidate in straightGridRefs)
            //{
            //    var parallelGroup = straightGridRefs.Where(item => candidate.Line.IsParallelTo(item.Line)).ToList();
            //    if (parallelGroup.Count > maxParallelCount)
            //    {
            //        maxParallelCount = parallelGroup.Count;
            //        retainedGridRefs = parallelGroup;
            //    }
            //}
            //// 直线中未进入保留平行组的数量
            //int nonParallelRefCount = straightGridRefs.Count - retainedGridRefs.Count;
            //// 使用筛选后的轴网和 Reference 继续后续标注逻辑
            //List<Grid> grids = retainedGridRefs.Select(item => item.Grid).ToList();
            //List<Reference> refsForDimension = retainedGridRefs.Select(item => item.Ref).ToList();
            //// 例如，后续构造尺寸引用时使用 refsForDimension，

            ////标注放置点设置为无捕捉，选择放置点
            //XYZ selPoint = uiDoc.Selection.PickPoint(ObjectSnapTypes.None, "选择尺寸放置点");
            ////标注引用集合
            //ReferenceArray referenceArray1 = new ReferenceArray();
            //foreach (var g in refsForDimension)
            //{
            //    Grid grid = doc.GetElement(g) as Grid;
            //    if (grid != null && grid.Curve is Line)
            //    {
            //        referenceArray1.Append(g);
            //    }
            //}
            ////取任意轴网定位线，拾取点作垂涎，以此为尺寸标注线
            //Grid tmpGrid = doc.GetElement(refsForDimension.FirstOrDefault()) as Grid;
            //Line tempLine = tmpGrid.Curve as Line;
            ////无限延长线保证放置点投影到线上
            //tempLine.MakeUnbound();
            ////点Z值坐标调0，轴网基准在0
            //selPoint = new XYZ(selPoint.X, selPoint.Y, 0);
            ////取投影点
            //XYZ targetPoint = tempLine.Project(selPoint).XYZPoint;
            ////两点确定方向向量，转为单位向量
            //XYZ direction = (targetPoint - selPoint).Normalize();
            ////创建标注线
            //Line dimLine = Line.CreateUnbound(selPoint, direction);
            ////DimensionType dimType = new FilteredElementCollector(doc).OfClass(typeof(DimensionType)).FirstOrDefault() as DimensionType;
            //// 获取线性尺寸标注的默认类型ID
            //ElementId defaultDimTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.LinearDimensionType);
            //DimensionType dimType = doc.GetElement(defaultDimTypeId) as DimensionType;

            //// 找出间距最大的两根平行轴网，作为总尺寸的两端引用
            //var _List = new List<Reference>();
            //if (retainedGridRefs.Count >= 2)
            //{
            //    double maxDistance = -1.0;
            //    Reference farthestRef1 = null;
            //    Reference farthestRef2 = null;
            //    for (int i = 0; i < retainedGridRefs.Count - 1; i++)
            //    {
            //        Line line1 = retainedGridRefs[i].Line;
            //        XYZ direction2 = line1.Direction.Normalize();
            //        for (int j = i + 1; j < retainedGridRefs.Count; j++)
            //        {
            //            Line line2 = retainedGridRefs[j].Line;
            //            // 平行线间距：将两线起点连线投影到垂直于轴线方向的方向上
            //            XYZ betweenOrigins = line2.Origin - line1.Origin;
            //            double distance = betweenOrigins.CrossProduct(direction2).GetLength();
            //            if (distance > maxDistance)
            //            {
            //                maxDistance = distance;
            //                farthestRef1 = retainedGridRefs[i].Ref;
            //                farthestRef2 = retainedGridRefs[j].Ref;
            //            }
            //        }
            //    }
            //    if (farthestRef1 != null && farthestRef2 != null)
            //    {
            //        _List.Add(farthestRef1);
            //        _List.Add(farthestRef2);
            //    }
            //}
            //var totalRefs = new ReferenceArray();
            //if (_List.Count == 2)
            //{
            //    totalRefs.Append(_List[0]);
            //    totalRefs.Append(_List[1]);
            //}
            //// 单位：毫米。正负号控制偏移到轴网方向的哪一侧
            //double totalOffsetMm = 600.0;
            //double totalOffset = totalOffsetMm / 304.8;
            //// 轴网方向，作为尺寸线的平移方向
            //XYZ gridDirection = tempLine.Direction.Normalize();
            //// 可通过正负号调整总尺寸线位置
            //Line totalDimensionLine = Line.CreateUnbound(selPoint + gridDirection * totalOffset, direction);
            //using (Transaction tx = new Transaction(doc, "平行轴线双道尺寸标注"))
            //{
            //    tx.Start();
            //    doc.Create.NewDimension(activeView, dimLine, referenceArray1, dimType);
            //    // 在此处使用对应的尺寸线创建总尺寸
            //    doc.Create.NewDimension(activeView, totalDimensionLine, totalRefs, dimType);
            //    tx.Commit();
            //}
            //////结束报告直线操作
            ////TaskDialog.Show("轴网筛选结果", $"已标注平行轴网：{retainedGridRefs.Count} 个\n" + $"排除非直线或无效轴网：{nonStraightRefCount} 个\n" + $"排除非平行轴网：{nonParallelRefCount} 个");
            ////结束报告并尝试顺序改名
            //TaskDialog taskDialog = new TaskDialog("轴网标注结果");
            //taskDialog.MainContent = $"已标注平行轴网：{retainedGridRefs.Count} 个\n" + $"排除非直线或无效轴网：{nonStraightRefCount} 个\n" + $"排除非平行轴网：{nonParallelRefCount} 个";
            //taskDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink1, "从1开始重排轴号");
            //taskDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink2, "从A开始重排轴号");
            //taskDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink3, "不重排轴号并退出");
            //TaskDialogResult result = taskDialog.Show();

            //if (result == TaskDialogResult.CommandLink1 || result == TaskDialogResult.CommandLink2)
            //{
            //    bool useLetters = result == TaskDialogResult.CommandLink2;
            //    int maxCount = useLetters ? 26 : 99;
            //    if (retainedGridRefs.Count > maxCount)
            //    {
            //        TaskDialog.Show("重排轴号数量过多", useLetters ? $"保留的轴网有 {retainedGridRefs.Count} 个，超过 A 到 Z 的范围（26 个）。"
            //                : $"保留的轴网有 {retainedGridRefs.Count} 个，超过 1 到 99 的范围（99 个）。");
            //        //return Result.Cancelled;
            //    }
            //    // 用轴网中点的 XY 坐标排序
            //    var orderedGrids = retainedGridRefs.Select(item =>
            //        {
            //            Line line = item.Line;
            //            XYZ midpoint = (line.GetEndPoint(0) + line.GetEndPoint(1)) * 0.5;
            //            return new { item.Grid, X = midpoint.X, Y = midpoint.Y };
            //        }).OrderBy(item => item.X + item.Y).ThenBy(item => item.X).ThenBy(item => item.Y).ToList();
            //    List<string> targetNames = Enumerable.Range(0, orderedGrids.Count).Select(i => useLetters ? ((char)('A' + i)).ToString() : (i + 1).ToString()).ToList();
            //    // 检查目标名称是否被未参与重排的轴网占用
            //    var selectedGridIds = new HashSet<ElementId>(retainedGridRefs.Select(item => item.Grid.Id));
            //    var occupiedNames = new FilteredElementCollector(doc).OfClass(typeof(Grid)).Cast<Grid>().Where(grid => !selectedGridIds.Contains(grid.Id))
            //        .Select(grid => grid.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            //    string conflictName = targetNames.FirstOrDefault(occupiedNames.Contains);
            //    if (conflictName != null)
            //    {
            //        TaskDialog.Show("无法重排轴号", $"目标轴号“{conflictName}”已被未参与重排的轴网使用，未修改任何轴号。");
            //        return Result.Cancelled;
            //    }
            //    doc.NewTransaction(() =>
            //    {
            //        // 先改成唯一临时名称，避免参与重排的轴网之间发生名称冲突
            //        for (int i = 0; i < orderedGrids.Count; i++)
            //        {
            //            orderedGrids[i].Grid.Name =
            //                $"__GRID_RENAME_TEMP_{Guid.NewGuid():N}_{i}";
            //        }
            //        // 再设置最终名称
            //        for (int i = 0; i < orderedGrids.Count; i++)
            //        {
            //            orderedGrids[i].Grid.Name = targetNames[i];
            //        }
            //    }, useLetters ? "从A开始重排轴号" : "从1开始重排轴号");

            //    TaskDialog.Show("轴号重排完成", $"已将 {orderedGrids.Count} 根轴网按中点坐标顺序重排为 " + $"{targetNames.FirstOrDefault()} 至 {targetNames.LastOrDefault()}。");
            //}
            //else if (result == TaskDialogResult.CommandLink3)
            //{
            //    return Result.Succeeded;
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

            ////1213 改标记牌放置
            //GuidanceSignPlaceView guidanceSignPlace = new GuidanceSignPlaceView(uiApp);
            //guidanceSignPlace.Show();
            ////1213 改标记牌管理
            //GuidanceSignManagerView guidanceSignManager = new GuidanceSignManagerView(uiApp);
            //guidanceSignManager.Show();
            ////1214 改删除逻辑，解决无效cad连接问题，先解锁再删除试一下
            //// 1. 收集所有的 CAD 实例 (包括导入的和链接的)
            //var importInstances = new FilteredElementCollector(doc)
            //    .OfClass(typeof(ImportInstance))
            //    .Cast<ImportInstance>()
            //    .ToList();
            //// 2. 收集所有的 CADLinkType (管理链接面板中的项)
            //var cadLinkTypes = new FilteredElementCollector(doc)
            //    .OfClass(typeof(CADLinkType))
            //    .Cast<CADLinkType>()
            //    .ToList();
            //string actionName = "temp";
            //NewTransaction.Execute(doc, actionName, () =>
            //{
            //    // ====== 第一步：解锁并删除所有的 ImportInstance (实例) ======
            //    foreach (var instance in importInstances)
            //    {
            //        if (!instance.IsValidObject) continue;
            //        try
            //        {
            //            // 核心：若被锁定必须先解锁，否则 Delete 必报错
            //            if (instance.Pinned)
            //            {
            //                instance.Pinned = false;
            //            }
            //            doc.Delete(instance.Id);
            //        }
            //        catch
            //        {
            //            // 忽略个别受保护无法删除的实例，保证主流程继续
            //        }
            //    }
            //    // ====== 第二步：删除 CADLinkType (类型/管理链接中的项) ======
            //    foreach (var linkType in cadLinkTypes)
            //    {
            //        if (!linkType.IsValidObject) continue;
            //        try
            //        {
            //            if (linkType.Pinned)
            //            {
            //                linkType.Pinned = false;
            //            }
            //            // 检查元素是否依然有效（因为有些在删除实例时可能已经被级联删除了）
            //            if (doc.GetElement(linkType.Id) != null)
            //            {
            //                doc.Delete(linkType.Id);
            //            }
            //        }
            //        catch
            //        {
            //            // 捕获失效链接可能引发的 InternalException 等
            //        }
            //    }
            //});
            ////例程结束
            return Result.Succeeded;
        }

        public Dimension CreateLinearDimension(Document doc, XYZ pt1, XYZ pt2, SketchPlane sketch)
        {
            // first create line
            Line line = Line.CreateBound(pt1, pt2);
            ModelCurve modelcurve = doc.Create.NewModelCurve(line, sketch);
            ReferenceArray ra = new ReferenceArray();
            ra.Append(modelcurve.GeometryCurve.GetEndPointReference(0));
            ra.Append(modelcurve.GeometryCurve.GetEndPointReference(1));
            return doc.Create.NewDimension(doc.ActiveView, line, ra);
        }
        private Reference FindCenterReferenceParallelToGrid(FamilyInstance fi, XYZ gridDirection, XYZ viewDirection)
        {
            if (fi == null || gridDirection == null || viewDirection == null)
                return null;

            XYZ gridDir = gridDirection.Normalize();
            XYZ viewDir = viewDirection.Normalize();

            Transform transform = fi.GetTransform();

            // 对常见族，CenterLeftRight 的法向沿实例局部 X，
            // CenterFrontBack 的法向沿实例局部 Y。
            var candidates = new[]
            {
                new
                {
                    Type = FamilyInstanceReferenceType.CenterLeftRight,
                    Normal = transform.BasisX.Normalize()
                },
                new
                {
                    Type = FamilyInstanceReferenceType.CenterFrontBack,
                    Normal = transform.BasisY.Normalize()
                }
            };

            const double tolerance = 1e-3;

            foreach (var candidate in candidates)
            {
                XYZ normal = candidate.Normal;

                // 参考面平行于轴网：参考面法向垂直于轴网方向。
                bool parallelToGrid =
                    Math.Abs(normal.DotProduct(gridDir)) < tolerance;

                // 参考面垂直于当前视图：参考面法向平行于视图方向。
                bool perpendicularToView =
                    Math.Abs(Math.Abs(normal.DotProduct(viewDir)) - 1.0) < tolerance;

                if (!parallelToGrid || !perpendicularToView)
                    continue;

                IList<Reference> references = fi.GetReferences(candidate.Type);

                if (references != null && references.Count > 0)
                    return references[0];
            }

            return null;
        }

        private double DotProduct2D(XYZ p, XYZ v) => p.X * v.X + p.Y * v.Y;

        /// <summary>
        /// 获取轴线在特定视图下的 Curve Reference
        /// </summary>
        private Reference GetGridReference(Grid grid, View view)
        {
            Options opt = new Options { View = view, ComputeReferences = true };
            foreach (GeometryObject obj in grid.get_Geometry(opt))
            {
                if (obj is Line line && line.Reference != null)
                {
                    return line.Reference;
                }
            }
            return null;
        }
        /// <summary>
        /// 获取可载入族与轴线平行的中心参考平面 Reference
        /// </summary>
        private Reference GetParallelFamilyReference(FamilyInstance fi, XYZ gridDir)
        {
            // 尝试直接获取预设的中心基准面
            var typesToTry = new[]
            {
                FamilyInstanceReferenceType.CenterLeftRight,
                FamilyInstanceReferenceType.CenterFrontBack
            };

            foreach (var refType in typesToTry)
            {
                var refs = fi.GetReferences(refType);
                if (refs != null && refs.Count > 0)
                {
                    // 实际工程中可进一步检验基准面朝向是否完全平行；
                    // 在大多数常规族定义中，返回的中心面能满足与轴线的正交标注。
                    return refs.First();
                }
            }
            return null;
        }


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
