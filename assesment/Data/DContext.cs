using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using assesment.Model;
using Microsoft.EntityFrameworkCore;

namespace assesment.Data
{
    public class DContext:DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients {  get; set; }
        public DbSet<Appointment> Appointments {  get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-0OSQ4LI;Initial Catalog=Medical;Integrated Security=True;Trust Server Certificate=True");
        }

    }
}
