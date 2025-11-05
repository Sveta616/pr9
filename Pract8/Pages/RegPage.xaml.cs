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
    /// Логика взаимодействия для RegPage.xaml
    /// </summary>
    public partial class RegPage : Page
    {
        public Doctor newDoc = new Doctor();
        public RegPage()
        {
            InitializeComponent();
            DataContext = newDoc;
        }

        private void RegisterBut_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrEmpty(newDoc.LastName) || string.IsNullOrEmpty(newDoc.Name) || string.IsNullOrEmpty(newDoc.Specialisation) || string.IsNullOrEmpty(Password.Text))
            {

                MessageBox.Show("Заполните все поля");


                return;
            }
            if (Password.Text != ConfirmPassword.Text)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }
            newDoc.Password = Password.Text;
            newDoc.Id = newDoc.DoctorID();
            newDoc.SaveToFile();
            MessageBox.Show($"Врач зарегистрирован под ID: {newDoc.Id}");
        }

        private void BackBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
