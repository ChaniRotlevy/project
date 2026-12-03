using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        // קשר: למשתמש יכולים להיות מספר תורים
        public ICollection<Appointment>? Appointments { get; set; } = new List<Appointment>();
    }
}
