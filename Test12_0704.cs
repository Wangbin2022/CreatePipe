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

            //1214 轴网标注
            // 仅允许在平面或天花板平面视图中执行
            if (activeView.ViewType != ViewType.FloorPlan &&
                activeView.ViewType != ViewType.CeilingPlan &&
                activeView.ViewType != ViewType.EngineeringPlan)
            {
                TaskDialog.Show("错误", "请在平面视图中运行此命令！");
                return Result.Failed;
            }

            //1215 传统轴网标注测试 
            //IList<Reference> selectedRefs = uiDoc.Selection.PickObjects(ObjectType.Element, new GridFilter(), "请框选需要标注的轴网（支持框选水平和竖直轴线）");
            //if (selectedRefs.Count < 2) return Result.Cancelled;
            ////// 提取轴线对象，仅处理直线型轴线
            //List<Grid> grids = selectedRefs.Select(r => doc.GetElement(r) as Grid).Where(g => g != null && g.Curve is Line).ToList();
            ////要先检验轴网之间全部平行，自动排除

            IList<Reference> selectedRefs = uiDoc.Selection.PickObjects(ObjectType.Element, new GridFilter(), "请框选需要标注的轴网（支持框选水平和竖直轴线）");
            if (selectedRefs == null || selectedRefs.Count < 2) return Result.Cancelled;
            // 保存有效直线轴网及对应的原始 Reference
            var straightGridRefs = new List<(Reference Ref, Grid Grid, Line Line)>();
            int nonStraightRefCount = 0;
            foreach (Reference reference in selectedRefs)
            {
                Grid grid = doc.GetElement(reference) as Grid;
                if (grid?.Curve is Line line)
                {
                    straightGridRefs.Add((reference, grid, line));
                }
                else
                {
                    // 包括无法解析为 Grid 的 Reference，以及圆弧等非直线轴网
                    nonStraightRefCount++;
                }
            }
            if (straightGridRefs.Count == 0)
            {
                TaskDialog.Show("轴网筛选结果", $"未找到可用于标注的直线轴网。\n排除非直线或无效轴网：{nonStraightRefCount} 个。");
                return Result.Cancelled;
            }
            // 找出与其他直线平行数量最多的基准线。
            // 与基准线方向平行的轴网组成保留组。
            // 数量相同时保留 selectedRefs 中较早出现的基准线对应组。
            List<(Reference Ref, Grid Grid, Line Line)> retainedGridRefs = null;
            int maxParallelCount = 0;
            foreach (var candidate in straightGridRefs)
            {
                var parallelGroup = straightGridRefs.Where(item => candidate.Line.IsParallelTo(item.Line)).ToList();
                if (parallelGroup.Count > maxParallelCount)
                {
                    maxParallelCount = parallelGroup.Count;
                    retainedGridRefs = parallelGroup;
                }
            }
            // 直线中未进入保留平行组的数量
            int nonParallelRefCount = straightGridRefs.Count - retainedGridRefs.Count;
            // 使用筛选后的轴网和 Reference 继续后续标注逻辑
            List<Grid> grids = retainedGridRefs.Select(item => item.Grid).ToList();
            List<Reference> refsForDimension = retainedGridRefs.Select(item => item.Ref).ToList();
            // 例如，后续构造尺寸引用时使用 refsForDimension，

            //标注放置点设置为无捕捉，选择放置点
            XYZ selPoint = uiDoc.Selection.PickPoint(ObjectSnapTypes.None, "选择尺寸放置点");
            //标注引用集合
            ReferenceArray referenceArray1 = new ReferenceArray();
            foreach (var g in refsForDimension)
            {
                Grid grid = doc.GetElement(g) as Grid;
                if (grid != null && grid.Curve is Line)
                {
                    referenceArray1.Append(g);
                }
            }
            //取任意轴网定位线，拾取点作垂涎，以此为尺寸标注线
            Grid tmpGrid = doc.GetElement(refsForDimension.FirstOrDefault()) as Grid;
            Line tempLine = tmpGrid.Curve as Line;
            //无限延长线保证放置点投影到线上
            tempLine.MakeUnbound();
            //点Z值坐标调0，轴网基准在0
            selPoint = new XYZ(selPoint.X, selPoint.Y, 0);
            //取投影点
            XYZ targetPoint = tempLine.Project(selPoint).XYZPoint;
            //两点确定方向向量，转为单位向量
            XYZ direction = (targetPoint - selPoint).Normalize();
            //创建标注线
            Line dimLine = Line.CreateUnbound(selPoint, direction);
            DimensionType dimType = new FilteredElementCollector(doc).OfClass(typeof(DimensionType)).FirstOrDefault() as DimensionType;
            using (Transaction tx = new Transaction(doc, "自动轴网尺寸标注"))
            {
                tx.Start();
                doc.Create.NewDimension(activeView, dimLine, referenceArray1, dimType);
                tx.Commit();
            }



            //结束报告直线操作
            TaskDialog.Show("轴网筛选结果", $"已标注平行轴网：{retainedGridRefs.Count} 个\n" + $"排除非直线或无效轴网：{nonStraightRefCount} 个\n" + $"排除非平行轴网：{nonParallelRefCount} 个");


         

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
}
