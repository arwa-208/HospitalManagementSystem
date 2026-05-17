using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HospitalManagementSystem.Models
{
    public class Service
    {
        [Key]
        public int Service_Id { get; set; }

        [Required]
        public string Service_Name { get; set; }

        [Required]
        public string Service_type { get; set; }

        [Required]
        public decimal Unit_price { get; set; }

        [Required]
        public string Description { get; set; }

        public Department Department { get; set; }

        [ForeignKey("Department")]
        public int Dept_Id { get; set; }






    }
}
