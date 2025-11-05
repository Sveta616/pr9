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
    /// Логика взаимодействия для AppointmentPage.xaml
    /// </summary>
    public partial class AppointmentPage : Page
    {
        public Patient pat = new Patient();

        public AppointmentPage(Patient patient)
        {
            InitializeComponent();
            pat = patient;
            DataContext = pat;
            Loaded += MainPage_Loaded;
        }
        private void MainPage_Loaded(object sender, RoutedEventArgs e)  
        {
            LoadInfo();
            LoadAppointment();
        }
        private void LoadInfo()
        {

            PacientInfoText.Text = $"{pat.LastName} {pat.Name} (ID: {pat.Id})";
        }

        private void LoadAppointment()
        {

            AppointmentHistoryListView.ItemsSource = pat.AppointmentStories
                .OrderByDescending(a => a.Date)
                .ToList();
        }

        private void SaveAppointmentBut_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(DiagnosisTextBox.Text))
            {


                MessageBox.Show("Введите диагноз");

                return;
            }

            var newAppointment = new Appointment
            {

                Date = DateTime.Now,

                DoctorId = MainWindow.CurrentDoctor.Id,
                Diagnosis = DiagnosisTextBox.Text,
                Recommendations = RecommendationsTextBox.Text


            };

            pat.AppointmentStories.Add(newAppointment);
            pat.SaveToFile();
            MessageBox.Show("Прием записан");
            LoadAppointment();
            DiagnosisTextBox.Text = "";
            RecommendationsTextBox.Text = "";
        }

        private void EditPatientBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditPatientPage(pat));
        }

        private void BackBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
