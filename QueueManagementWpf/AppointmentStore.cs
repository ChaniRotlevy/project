using System.Collections.ObjectModel;

namespace QueueManagementWpf;

public class AppointmentItem
{
    public string CustomerName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string? Notes { get; set; }   // שדה אופציונלי
}

public static class AppointmentStore
{
    public static ObservableCollection<AppointmentItem> Items { get; } = new()
    {
        new AppointmentItem { CustomerName = "דוד כהן", ServiceName = "ייעוץ", Date = DateTime.Today.AddDays(1) },
        new AppointmentItem { CustomerName = "משה לוי", ServiceName = "פגישה", Date = DateTime.Today.AddDays(2), Notes = "להביא מסמכים" }
    };
}