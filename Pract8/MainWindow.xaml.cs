using Pract8.Pages;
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

namespace Pract8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static Doctor CurrentDoctor = new Doctor();
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
            ThemeHelper.ApplySaved();
        }
        private void LightThemeMenuItem_Click(object sender, RoutedEventArgs e)
        {

            ThemeHelper.Apply("Styles/Theme/LightTheme.xaml");

        }


        private void DarkThemeMenuItem_Click(object sender, RoutedEventArgs e)
        {


            ThemeHelper.Apply("Styles/Theme/DarkTheme.xaml");

        }


    }
}