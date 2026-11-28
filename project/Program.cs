using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
namespace Entities
{
    public class Program : DbContext
    {
        static void Main(string[] args)
        {
            QueueManagement context = new QueueManagement();

            //context.Database.EnsureCreated();

            //Console.WriteLine("Created !");
            //using (var ctx = new QueueManagement())
            //{
            //    //ctx.Database.EnsureCreated();
            //    var newUser = new User
            //    {
            //        Name = "ישראל ישראלי",
            //        Email = "israel@example.com",
            //        Phone = "050-0000000"
            //    };
            //    ctx.Users.Add(newUser);
            //    var newService = new Services
            //    {
            //        Name = "ייעוץ כללי",
            //        Description = "שירות ייעוץ ראשוני ללקוח",
            //        DurationMinutes = 30
            //    };
            //    ctx.Services.Add(newService);
            //    ctx.SaveChanges();
            //    var newAppointment = new Appointments
            //    {
            //        TicketNumber = 101,
            //        UserId = newUser.Id,
            //        ServiceId = newService.Id,
            //        AppointmentTime = DateTime.Now.AddHours(1),
            //        Status = AppointmentStatus.Pending
            //    };
            //    ctx.Appointments.Add(newAppointment);
            //    ctx.SaveChanges();
            //    Console.WriteLine("הנתונים נוספו בהצלחה במסד הנתונים!");
            //}

            // דוגמה לשימוש ב-CRUD עבור משתמשים
            //create
            Console.WriteLine("Please type name:");
            string name = Console.ReadLine();
            Console.WriteLine("Please type email:");
            string email = Console.ReadLine();
            Console.WriteLine("Please type phone:");
            string phone = Console.ReadLine();
            User u = new User() { Name = name, Email = email, Phone = phone };
            Console.WriteLine(CreateUser(u) ? $"User created with Id {u.Id}" : "Create failed");
            //read
            List<User> users = GetAllUsers();
            Console.WriteLine($"There are {users.Count} users in the database");
            foreach (User item in users)
                Console.WriteLine($"{item.Id}: {item.Name}, {item.Email}, {item.Phone}");
            //update
            Console.WriteLine("Please type the Id of the user to update:");
            int idToUpdate = int.Parse(Console.ReadLine());
            Console.WriteLine("Please type new name:");
            string newName = Console.ReadLine();
            Console.WriteLine("Please type new email:");
            string newEmail = Console.ReadLine();
            Console.WriteLine("Please type new phone:");
            string newPhone = Console.ReadLine();
            User uUpdated = new User() { Id = idToUpdate, Name = newName, Email = newEmail, Phone = newPhone };
            Console.WriteLine(UpdateUser(uUpdated) ? "User updated" : "Update failed");
            //delete
            Console.WriteLine("Please type the Id of the user to delete:");
            int idToDelete = int.Parse(Console.ReadLine());
            User uDeleted = new User() { Id = idToDelete };
            Console.WriteLine(DeleteUser(uDeleted) ? "User deleted" : "Delete failed");

        }
        static bool CreateUser(User user)
        {
            try
            {
                using (QueueManagement ctx = new QueueManagement())
                {
                    ctx.Users.Add(user);
                    ctx.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }
        static List<User> GetAllUsers()
        {
            try
            {
                using (QueueManagement ctx = new QueueManagement())
                {
                    return ctx.Users.ToList();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new List<User>();
            }
        }
        static bool UpdateUser(User user)
        {
            try
            {
                using (QueueManagement ctx = new QueueManagement())
                {
                    ctx.Users.Attach(user);
                    ctx.Entry(user).State = EntityState.Modified;
                    ctx.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }
        static bool DeleteUser(User user)
        {
            try
            {
                using (QueueManagement ctx = new QueueManagement())
                {
                    ctx.Users.Attach(user);
                    ctx.Entry(user).State = EntityState.Deleted;
                    ctx.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }
    }

}
public enum AppointmentStatus
{
    Pending,   // ממתין בתור
    Serving,   // בטיפול כעת
    Completed, // הושלם
    Cancelled  // בוטל
}