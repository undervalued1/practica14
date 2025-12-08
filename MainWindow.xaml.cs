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
using WPF_praktika3.Styles.Themes;
using WPF_praktikaa7.Pages;

namespace WPF_praktikaa7
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainFrame.Navigate(new MainPage());
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            ThemeHelper.ToggleTheme();
        }
    }
}