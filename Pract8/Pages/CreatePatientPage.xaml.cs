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
    /// Логика взаимодействия для CreatePatient.xaml
    /// </summary>
    public partial class CreatePatient : Page
    {
        private Patient newPat= new Patient();
        public CreatePatient()
        {
            InitializeComponent();
            DataContext = newPat;
        }

       

        private void CancelBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Create_Click (object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(newPat.LastName) || string.IsNullOrEmpty(newPat.Name))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            newPat.Id = newPat.PatientID();
            newPat.AppointmentStories = new List<Appointment>();
            newPat.SaveToFile();

            MessageBox.Show($"Пациент создан под ID: {newPat.Id}");
        }
    }
}
