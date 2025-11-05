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
    public class Doctor : INotifyPropertyChanged
    {
        private string name { get; set; } = "Света";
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
        private string lastName { get; set; } = "";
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

        private string specialisation { get; set; } = "";

        public string Specialisation
        {
            get => specialisation;
            set
            {
                if (specialisation != value)
                {
                    specialisation = value;
                    OnPropertyChanged();
                }
            }
        }

        private string password { get; set; } = "";

        public string Password
        {
            get => password;
            set
            {
                if (password != value)
                {
                    password = value;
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

        public int DoctorID()
        {

            Random rnd = new Random();
            int id;
            do
            {
                id = rnd.Next(10000, 99999);


            } while (File.Exists($"D_{id}.json"));

            return id;

        }


        public void SaveToFile()
        {
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(this, options);
            File.WriteAllText($"D_{Id}.json", json);

        }

        public static Doctor? LoadFromFIle(int ID)
        {
            string path = $"D_{ID}.json";

            if (File.Exists(path))
            {

                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<Doctor>(json);

            }
            else { MessageBox.Show("Такого доктора нет"); }

            return null;


        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
 }
