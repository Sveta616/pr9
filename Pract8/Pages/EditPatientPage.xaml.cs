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
    /// Логика взаимодействия для EditPatientPage.xaml
    /// </summary>
    public partial class EditPatientPage : Page
    {
        public Patient pat = new Patient();
        public EditPatientPage(Patient patient)
        {
            InitializeComponent();
            pat= patient;
            DataContext = pat;
            LoadInfo();

        }
        private void LoadInfo()
        {

            PatientID.Text = pat.Id.ToString();
        }
        

        private void SaveBut_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(pat.LastName) || string.IsNullOrEmpty(pat.Name))
            {

                MessageBox.Show("Заполните все поля");
                return;
            }

            pat.SaveToFile();
            MessageBox.Show("Информация изменина");
        }

        private void CancelBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
