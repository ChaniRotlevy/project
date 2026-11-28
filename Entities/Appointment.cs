using System;

namespace Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public int TicketNumber { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;

        // שינוי ל-int? כדי למנוע שגיאות כאשר תור טרם שובץ לעובד
        public int? StaffId { get; set; }
        public Staff? Staff { get; set; }

        public DateTime AppointmentTime { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    }
}