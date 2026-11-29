using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using CreatePipe.filter;
using CreatePipe.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;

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
            Autodesk.Revit.DB.View view = uiDoc.ActiveView;
            UIApplication uiApp = commandData.Application;

            ////1128 HY4改后
            // 主流程：候选集只收集一次；需 using Autodesk.Revit.UI;
            var columns = new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements();
            var beams = new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements();
            var floors = new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToElements();
            var beamAndFloor = beams.Concat(floors).ToList();

            int ok = 0, fail = 0;
            const double expand = 0.01; // ft ≈ 3mm

            using (Transaction t = new Transaction(doc, "自动调整几何连接关系"))
            {
                t.Start();
                foreach (Element c in columns)
                    foreach (Element n in GetIntersectingElements(doc, c, expand, beamAndFloor,
                                 BuiltInCategory.OST_StructuralFraming, BuiltInCategory.OST_Floors))
                        if (EnsureJoinOrder(doc, c, n) == 0) ok++; else fail++;

                doc.Regenerate(); // 阶段 1 改了几何，阶段 2 的包围盒需重算

                foreach (Element b in beams)
                    foreach (Element n in GetIntersectingElements(doc, b, expand, floors,
                                 BuiltInCategory.OST_Floors))
                        if (EnsureJoinOrder(doc, b, n) == 0) ok++; else fail++;
                t.Commit();
            }
            TaskDialog.Show("几何连接", $"校正成功 {ok} 对，失败/跳过 {fail} 对（详见调试输出）");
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

            return Result.Succeeded;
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
