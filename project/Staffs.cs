using System.Collections.Generic;

namespace Entities
{
    public class Staffs
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // מפתח זר אופציונלי או חובה לשירות
        public int? ServiceId { get; set; }
        public Services? Service { get; set; }

        public ICollection<Appointments> Appointments { get; set; } = new List<Appointments>();
    }
}