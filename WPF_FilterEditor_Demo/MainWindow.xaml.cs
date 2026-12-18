using System.Drawing;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Syncfusion.Data;
using Syncfusion.SfSkinManager;
using Syncfusion.UI.Xaml.Grid;

namespace WPF_FilterEditor_Demo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            dataGrid.ItemsSource = Employee.Generate(200);

            dataGrid.Columns["Department"].FilterPredicates.Add(new FilterPredicate
            {
                FilterType = FilterType.Equals,
                FilterValue = "Engineering"
            });
            dataGrid.Columns["Salary"].FilterPredicates.Add(new FilterPredicate
            {
                FilterType = FilterType.GreaterThan,
                FilterValue = 80000d
            });

            /* Application - level themes apply to the Filter Editor automatically.
               However, window-specific themes do not, since the Filter Editor opens in a separate window.
               Hence, we explicitly apply the DataGrid theme to the Filter Editor when it loads. */

            //this.dataGrid.FilterEditorWindowLoaded += (s, e) =>
            //{
            //    Theme currentTheme = SfSkinManager.GetTheme(this.dataGrid);
            //    if (currentTheme != null)
            //        SfSkinManager.SetTheme(e.FilterEditorWindow, currentTheme);
            //};

        }

        void OnPanelPositionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dataGrid == null)
                return;
            var text = ((ComboBoxItem)panelPosition.SelectedItem).Content.ToString();
            dataGrid.FilterPanelPosition = (FilterPanelPosition)Enum.Parse(typeof(FilterPanelPosition), text);
        }
       
        void OnClearFilters(object sender, RoutedEventArgs e) => dataGrid.ClearFilters();
    }
}
