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
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // קשר: למשתמש יכולים להיות מספר תורים
        public ICollection<Appointments>? Appointments { get; set; } = new List<Appointments>();
    }
}
