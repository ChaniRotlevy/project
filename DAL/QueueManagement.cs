using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
namespace Entities
{
    public class QueueManagement : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Service> Services { get; set; } = null!;
        public DbSet<Staff> Staffs { get; set; } = null!;
        public DbSet<Appointment> Appointments { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ביטול מחיקה מדורגת (Cascade Delete) מיותרת כדי למנוע קונפליקטים במבנה מעגלי
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Staff)
                .WithMany(s => s.Appointments)
                .OnDelete(DeleteBehavior.Restrict);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (Environment.UserName == "Tichnut")

                optionsBuilder.UseSqlServer("Data Source=Library;Initial Catalog=Queue_Management;User ID=tichnut;Password=****;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
            else
                optionsBuilder.UseSqlServer("Server = (localdb)\\MSSQLLocalDB; Database = TorimDb; Trusted_Connection = True;");

        }
    }
}
