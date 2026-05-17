using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        [Key]
        public int Doctor_Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Specialization { get; set; }

        [Required]
        public string Phone_no { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string License_no { get; set; }

        [Required]
        public string Qualification { get; set; }

        [Required]
        public int Years_of_experienc { get; set; }

        public virtual ICollection<Doctor_Appointment> Appointments { get; set; }

        public Department Department { get; set; }

        [ForeignKey("Department")]
        public int Dept_Id { get; set; }

        public virtual ICollection<Medical_Record> Medical_Records { get; set; }    
    }
}
