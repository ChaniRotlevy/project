using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO;

public class AppointmentDto
{
    public int Id { get; set; }
    public int TicketNumber { get; set; }
    public DateTime AppointmentTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string? StaffName { get; set; }
}
