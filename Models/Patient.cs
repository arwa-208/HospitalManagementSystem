using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HospitalManagementSystem.Models
{
    public class Patient
    {
        [Key]
        public int Patient_Id { get; set; }

        [Required]
        public string F_name { get; set; }

        [Required]
        public string L_name { get; set; }

        [Required]
        public string Phone_no { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public DateTime DOB { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        public string Blood_group { get; set; }

        [Required]
        public string Gender { get; set; }

        public virtual ICollection<Appointment> Appointments{ get; set; }






    }
}
