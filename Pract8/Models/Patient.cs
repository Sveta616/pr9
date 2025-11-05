using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace Pract8
{
    public class Patient : INotifyPropertyChanged
    {
        private string name { get; set; } = "Имя";
        public string Name
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged();
                }
            }
        }

        private string lastName { get; set; } = "фамилия";
        public string LastName
        {
            get => lastName;
            set
            {
                if (lastName != value)
                {
                    lastName = value;
                    OnPropertyChanged();
                }
            }
        }

        private string middleName { get; set; } = "";

        public string MiddleName
        {
            get => middleName;
            set
            {
                if (middleName != value)
                {
                    middleName = value;
                    OnPropertyChanged();
                }
            }
        }

        private DateTime birthday { get; set; }

        public DateTime Birthday
        {
            get => birthday;
            set
            {
                if (birthday != value)
                {
                    birthday = value;
                    OnPropertyChanged();
                }
            }
        }
        private DateTime lastAppointment { get; set; }

        public DateTime LastAppointment
        {
            get => lastAppointment;
            set
            {
                if (lastAppointment != value)
                {
                    lastAppointment = value;
                    OnPropertyChanged();
                }
            }
        }
        private string phoneNumber { get; set; } = "";

        public string PhoneNumber
        {
            get => phoneNumber;
            set
            {
                if (phoneNumber != value)
                {
                    phoneNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        private List<Appointment> appointmentStories { get; set; } = new List<Appointment>();

        public List<Appointment> AppointmentStories
        {
            get => appointmentStories;
            set
            {
                if (appointmentStories != value)
                {
                    appointmentStories = value;
                    OnPropertyChanged();
                }
            }
        }

        private int lastDoctor { get; set; }

        public int LastDoctor
        {
            get => lastDoctor;
            set
            {
                if (lastDoctor != value)
                {
                    lastDoctor = value;
                    OnPropertyChanged();
                }
            }
        }
        private string diagnosis { get; set; } = "";

        public string Diagnosis
        {
            get => diagnosis;
            set
            {
                if (diagnosis != value)
                {
                    diagnosis = value;
                    OnPropertyChanged();
                }
            }
        }
        private string recomendations { get; set; } = "";
        public string Recomendations
        {
            get => recomendations;
            set
            {
                if (recomendations != value)
                {
                    recomendations = value;
                    OnPropertyChanged();
                }
            }
        }

        private int id { get; set; }
        public int Id
        {
            get => id;
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged();
                }
            }
        }


        public int PatientID()
        {

            Random rnd = new Random();
            int id;
            do
            {
                id = rnd.Next(1000000, 9999999);


            } while (File.Exists($"P_{id}.json"));

            return id;

        }

        public void SaveToFile()
        {
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(this, options);
            File.WriteAllText($"P_{Id}.json", json);

        }

        public Patient? LoadFromFIle(int ID)
        {
            string path = $"P_{ID}.json";

            if (File.Exists(path))
            {

                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<Patient>(json);



            }
            else { MessageBox.Show("Такого пациента нет"); }

            return null;


        }
        public static List<Patient> LoadAllPacients()
        {

            List<Patient> pacients = new List<Patient>();

            var files = Directory.GetFiles(".", "P_*.json");

            foreach (var file in files)
            {



                var pacient = JsonSerializer.Deserialize<Patient>(File.ReadAllText(file));
                if (pacient != null)
                    pacients.Add(pacient);


            }

            return pacients;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
  }
