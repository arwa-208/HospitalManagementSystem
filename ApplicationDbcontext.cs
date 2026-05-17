using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagementSystem
{
    public class ApplicationDbcontext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            //connection to database
            options.UseSqlServer(" Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog=HospitalManagmentSystem; Integrated Security=true; TrustServerCertificate=True ");
        }
        public DbSet<Appointment> appointments { get; set; }
        public DbSet<Billing> billings { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<Doctor> doctors { get; set; }
        public DbSet<Medical_Record>medical_Records { get; set; }
        public DbSet<Patient> patients { get; set; }
        public DbSet<Service> services { get; set; }















    }
}
