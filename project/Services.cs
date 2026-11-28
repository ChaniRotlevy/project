using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Services
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int DurationMinutes { get; set; } // משך זמן משוער לתור

        public ICollection<Appointments> Appointments { get; set; } = new List<Appointments>();
        public ICollection<Staffs> StaffMembers { get; set; } = new List<Staffs>();
    }
}
