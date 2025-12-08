using System.Configuration;
using System.Data;
using System.Windows;
using WPF_praktika3.Styles.Themes;

namespace WPF_praktikaa7
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ThemeHelper.ApplyTheme("/Styles/Themes/LightTheme/LightTheme.xaml");
        }
    }

}
