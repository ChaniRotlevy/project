using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }=string.Empty;
        public string Description { get; set; }=string.Empty;
        public int DurationMinutes { get; set; } // משך זמן משוער לתור

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Staff> StaffMembers { get; set; } = new List<Staff>();
    }
}
