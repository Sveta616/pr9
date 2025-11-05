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
    /// Логика взаимодействия для PatientPage.xaml
    /// </summary>
    public partial class PatientPage : Page
    {
        private List<Patient> all = new List<Patient>();

        private Patient selecte= new Patient();
        public PatientPage()
        {
            InitializeComponent();
            Loaded += MainPage_Loaded;
        }
        private void MainPage_Loaded(object sender, RoutedEventArgs e)  
        {
            LoadPatients();
            LoadInfo();
        }

    
        private void LoadInfo()
        {
            Doctors.Text =  $"Доктор: {MainWindow.CurrentDoctor.LastName} {MainWindow.CurrentDoctor.Name} {MainWindow.CurrentDoctor.MiddleName}";
        }

        private void LoadPatients()
        {
            all = Patient.LoadAllPacients();
            PatientsListView.ItemsSource = null;
            PatientsListView.ItemsSource = all;
            TextBlockText.Text = $"Всего пациентов: {all.Count}";
        }

        private void EditPatientButt_Click(object sender, RoutedEventArgs e)
        {
            if (selecte == null || selecte.Id == 0)
            {
                MessageBox.Show("Выберите пациента из списка");
                return;
            }
            NavigationService.Navigate(new EditPatientPage(selecte));
        }

        private void CreatePatientBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreatePatient());
        }

        private void StartBut_Click(object sender, RoutedEventArgs e)
        {
            if (selecte == null || selecte.Id == 0)
            {
                MessageBox.Show("Выберите пациента из списка");
                return;
            }
            NavigationService.Navigate(new AppointmentPage(selecte));
        }

        private void ExitBut_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.CurrentDoctor = new Doctor();
            NavigationService.Navigate(new LoginPage());
        }

        private void PatientsListViewSelecte(object sender, SelectionChangedEventArgs e)
        {
            selecte = PatientsListView.SelectedItem as Patient;
        }


        private void DeletePatientBut_Click(object sender, RoutedEventArgs e)
        {
            if (selecte == null || selecte.Id == 0)
            {


                MessageBox.Show("Выберите пациента из списка");
                return;
            }


            var result = MessageBox.Show($"Вы уверены, что хотите удалить пациента {selecte.LastName} {selecte.Name} ?", "подтвердите", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {



                if (System.IO.File.Exists($"P_{selecte.Id}.json"))
                {

                    System.IO.File.Delete($"P_{selecte.Id}.json");
                }

                MessageBox.Show("Пациент удален");
                LoadPatients();


            }
        }
    }
 }

