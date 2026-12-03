using Entities;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Xml.Linq;

namespace DAL
{
    public class UserDal
    {
        public bool CreateUser(User user)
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
            catch (Exception ex) { Debug.WriteLine(ex.Message); return false; }
        }

        public List<User> GetAllUsers()
        {
            try
            {
                using (QueueManagement ctx = new QueueManagement())
                    return ctx.Users.ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.Message); return new List<User>(); }
        }
        public User? GetUserById(int id)
        {
            try
            {
                using (QueueManagement ctx = new QueueManagement())
                    return ctx.Users.Find(id);
            }
            catch (Exception ex) { Debug.WriteLine(ex.Message); return null; }
        }
        public bool UpdateUser(User user)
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
            catch (Exception ex) { Debug.WriteLine(ex.Message); return false; }
        }

        public bool DeleteUser(int id)
        {
            try
            {
                using (QueueManagement ctx = new QueueManagement())
                {
                    User? user = ctx.Users.Find(id);
                    if (user == null) return false;
                    ctx.Users.Remove(user);
                    ctx.SaveChanges();
                }
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.Message); return false; }
        }
    }
}