using ClinicManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ClinicManagmentSystem.Context
{


    public class ClinicDbContext(DbContextOptions<ClinicDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }


        ///Dbset
        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Doctor> Doctor { get; set; }

    }
}
