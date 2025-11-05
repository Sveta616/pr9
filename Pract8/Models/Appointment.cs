using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pract8
{
    public class Appointment
    {
        public DateTime Date { get; set; }
        public int DoctorId { get; set; }
        public string Diagnosis { get; set; } = "";
        public string Recommendations { get; set; } = "";
    }
}
