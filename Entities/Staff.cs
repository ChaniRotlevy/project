using System.Collections.Generic;

namespace Entities
{
    public class Staff
    {
        public int Id { get; set; }
        public string Name { get; set; }=string.Empty;

        // מפתח זר אופציונלי או חובה לשירות
        public int? ServiceId { get; set; }
        public Service? Service { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}