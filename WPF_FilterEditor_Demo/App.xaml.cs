using Syncfusion.SfSkinManager;
using Syncfusion.Themes.Windows11Dark.WPF;
using System.Configuration;
using System.Data;
using System.Windows;

namespace WPF_FilterEditor_Demo
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            SfSkinManager.ApplyThemeAsDefaultStyle = true;
            SfSkinManager.ApplicationTheme = new Theme("Windows11Dark");
        }
    }

}
