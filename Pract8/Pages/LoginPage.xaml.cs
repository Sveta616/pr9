using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
namespace Pract8.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginBut_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(InputID.Text) || string.IsNullOrEmpty(InputPassword.Text))
            {
                MessageBox.Show("Заполните все поля");


                return;
            }


            var load = Doctor.LoadFromFIle(Convert.ToInt32(InputID.Text));
            if (load != null && load.Password == InputPassword.Text)
            {

                MainWindow.CurrentDoctor = load;

                NavigationService.Navigate(new PatientPage());


                MessageBox.Show($"Здравствуйте, {load.LastName} {load.Name} {load.MiddleName}!");
            }
            else
            {


                MessageBox.Show("Неверный ID или пароль");
            }
        }

        private void RegisterBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegPage());
        }
    }
}
