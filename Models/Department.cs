using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HospitalManagementSystem.Models
{
    public class Department
    {
        [Key]
        public int Dept_Id { get; set; }

        [Required]
        public string Dept_name { get; set; }

        [Required]
        public string Location { get; set; }

        [Required]
        public int No_of_doctors { get; set; }

        [Required]
        public string Contact_number { get; set; }

        public virtual ICollection<Doctor> Doctors { get; set; }

        public virtual ICollection<Service> Services { get; set; }
        

    }
}
