using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using CreatePipe.cmd;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Input;

namespace CreatePipe
{
    /// <summary>
    /// TestWindow.xaml 的交互逻辑
    /// </summary>
    public partial class TestWindow : Window
    {
        //public PartTypeSelectorViewModel ViewModel { get; }
        public TestWindow(UIApplication uiApp)
        {
            InitializeComponent();
            this.DataContext = new TestWindowViewModel(uiApp);
            //ViewModel = new PartTypeSelectorViewModel();
            //this.DataContext = ViewModel;
        }

        private void btn_OK_Click(object sender, RoutedEventArgs e)
        {
            //System.Media.SystemSounds.Asterisk.Play();
            //System.Media.SystemSounds.Beep.Play();
            //System.Media.SystemSounds.Exclamation.Play();
            //System.Media.SystemSounds.Hand.Play();
            //System.Media.SystemSounds.Question.Play();
            //TaskDialog.Show("tt", ViewModel.SelectedPartType.ToString());
            this.Close();
        }
    }
    //public class PartTypeSelectorViewModel : ObserverableObject
    //{
    //    // 核心数据源：类别名称 -> 对应的零件类型集合
    //    private readonly Dictionary<string, List<PartType>> _categoryToPartTypesMap;
    //    public PartTypeSelectorViewModel()
    //    {
    //        // 1. 初始化 Revit 类别与对应 PartType 的字典映射 (按需增减)
    //        _categoryToPartTypesMap = new Dictionary<string, List<PartType>>
    //    {
    //        { "管件 (Pipe Fittings)", new List<PartType> { PartType.Normal, PartType.Elbow, PartType.Tee, PartType.Cross, PartType.Transition, PartType.Union, PartType.Cap } },
    //        { "管道附件 (Pipe Accessories)", new List<PartType> { PartType.Normal, PartType.ValveNormal, PartType.InlineSensor } },
    //        { "风管管件 (Duct Fittings)", new List<PartType> { PartType.Normal, PartType.Elbow, PartType.Tee, PartType.Cross, PartType.Transition } },
    //        { "桥架配件 (Cable Tray Fittings)", new List<PartType> { PartType.ChannelCableTrayCross, PartType.ChannelCableTrayMultiPort, PartType.ChannelCableTrayOffset, PartType.ChannelCableTrayTransition, PartType.LadderCableTrayUnion } }
    //    };
    //        //    // 2. 初始化时默认选中第一个类别
    //        SelectedCategory = CategoryList.FirstOrDefault();
    //    }
    //    // 第一个 ComboBox 的数据源（提取字典的所有 Key）
    //    public List<string> CategoryList => _categoryToPartTypesMap.Keys.ToList();
    //    private string _selectedCategory;
    //    public string SelectedCategory
    //    {
    //        get => _selectedCategory;
    //        set
    //        {
    //            if (_selectedCategory != value)
    //            {
    //                _selectedCategory = value;
    //                // 添加空值检查和 Key 存在性检查
    //                if (!string.IsNullOrEmpty(_selectedCategory) && _categoryToPartTypesMap.ContainsKey(_selectedCategory))
    //                {
    //                    AvailablePartTypes = _categoryToPartTypesMap[_selectedCategory];
    //                    SelectedPartType = AvailablePartTypes.FirstOrDefault();
    //                }
    //                else
    //                {
    //                    AvailablePartTypes = null;
    //                    SelectedPartType = PartType.Normal; // 或默认值
    //                }
    //                // 触发属性变更通知
    //                OnPropertyChanged();
    //            }
    //        }
    //    }
    //    //// 选中的类别
    //    //private string _selectedCategory;
    //    //public string SelectedCategory
    //    //{
    //    //    get => _selectedCategory;
    //    //    set
    //    //    {
    //    //        // 如果类别发生了变化
    //    //        if (_selectedCategory != value)
    //    //        {
    //    //            // 联动1：刷新第二个 ComboBox 的数据源
    //    //            AvailablePartTypes = _categoryToPartTypesMap[_selectedCategory];
    //    //            // 联动2：默认选中刷新后的第一个零件类型
    //    //            SelectedPartType = AvailablePartTypes.FirstOrDefault();
    //    //        }
    //    //    }
    //    //}
    //    // 第二个 ComboBox 的数据源
    //    private List<PartType> _availablePartTypes;
    //    public List<PartType> AvailablePartTypes
    //    {
    //        get => _availablePartTypes;
    //        set => SetProperty(ref _availablePartTypes, value);
    //    }
    //    // 最终选中的零件类型 (供 Revit API 调用的结果)
    //    private PartType _selectedPartType;
    //    public PartType SelectedPartType
    //    {
    //        get => _selectedPartType;
    //        set => SetProperty(ref _selectedPartType, value);
    //    }
    //}
    public class TestWindowViewModel : ObserverableObject
    {
        private UIApplication _uiapp;
        private UIDocument _uidoc;
        private Document _doc;
        public TestWindowViewModel(UIApplication uiApp)
        {
            _uiapp = uiApp;
            _uidoc = uiApp.ActiveUIDocument;
            _doc = _uidoc.Document;

        }
        //public List<string> AllFamilies { get; set; } = new List<string> { "a", "b", "c" };
        //public string SelectedFamily { get; set; } = "";
        //public ICommand TestCommand => new BaseBindingCommand(DrawTest);
        //private void DrawTest(object obj)
        //{
        //    TaskDialog.Show("tt", SelectedFamily);
        //}
        public List<string> AllFamilies { get; set; } =
       new List<string> { "1.5", "2", "3.14" };

        private string _selectedFamily = "";
        private readonly Dictionary<string, List<string>> _errors =
            new Dictionary<string, List<string>>();

        public string SelectedFamily
        {
            get => _selectedFamily;
            set
            {
                if (_selectedFamily == value)
                    return;

                _selectedFamily = value;
                OnPropertyChanged();

                ValidateSelectedFamily();
                ErrorsChanged?.Invoke(
                    this,
                    new DataErrorsChangedEventArgs(nameof(SelectedFamily)));

                OnPropertyChanged(nameof(InputError));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string InputError
        {
            get
            {
                if (double.TryParse(
                    SelectedFamily,
                    NumberStyles.Float,
                    CultureInfo.CurrentCulture,
                    out _))
                {
                    return "";
                }

                return string.IsNullOrWhiteSpace(SelectedFamily)
                    ? "请输入一个数字。"
                    : "输入无效，请输入 double 数值。";
            }
        }

        public bool HasErrors =>
            !double.TryParse(
                SelectedFamily,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out _);

        public IEnumerable GetErrors(string propertyName)
        {
            if (propertyName == nameof(SelectedFamily) &&
                _errors.TryGetValue(propertyName, out var errors))
            {
                return errors;
            }

            return null;
        }

        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;
        public ICommand TestCommand => new BaseBindingCommand(DrawTest);
        //public ICommand TestCommand => new BaseBindingCommand(DrawTest, CanDrawTest);

        private void DrawTest(object obj)
        {
            if (!double.TryParse(
                SelectedFamily,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out double value))
            {
                TaskDialog.Show("输入错误", "请输入有效的 double 数值。");
                return;
            }

            TaskDialog.Show("tt", value.ToString(CultureInfo.CurrentCulture));
        }

        private bool CanDrawTest(object obj) =>
            double.TryParse(
                SelectedFamily,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out _);

        private void ValidateSelectedFamily()
        {
            string propertyName = nameof(SelectedFamily);

            if (double.TryParse(
                SelectedFamily,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out _))
            {
                _errors.Remove(propertyName);
            }
            else
            {
                _errors[propertyName] = new List<string>
            {
                string.IsNullOrWhiteSpace(SelectedFamily)
                    ? "请输入一个数字。"
                    : "输入无效，请输入 double 数值。"
            };
            }
        }


        //public ICommand DrawTableCommand => new BaseBindingCommand(DrawTable);
        //private void DrawTable(object obj)
        //{
        //    TaskDialog.Show("tt", "PASS");
        //}

        //public string D { get; set; } = "0";
        //public ICommand SaveConfigCommand => new BaseBindingCommand(SaveConfig);
        //private void SaveConfig(object obj)
        //{
        //}
    }
}
