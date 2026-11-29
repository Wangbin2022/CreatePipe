using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace CreatePipe.filter
{
    public class GridFilter : ISelectionFilter
    {
        public bool AllowElement(Element elem) //0326加上类别过滤器
        {
            if (elem is Grid)
            {
                return true;
            }
            return false;
        }

        public bool AllowReference(Reference reference, XYZ position)
        {
            return true;
        }
    }
}
