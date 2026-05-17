using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HospitalManagementSystem.Models
{
    public class Billing
    {
        [Key]
        public int Bill_Id { get; set; }

        [Required]
        public DateTime Bill_date { get; set; }

        [Required]
        public decimal Total_amount { get; set; }

        [Required]
        public string Payment_status { get; set; }

        [Required]
        public string Payment_method { get; set; }

        [Required]
        public DateTime Due_date { get; set; }

        [ForeignKey("Appointment")]
        public int Appointment_Id { get; set; }
        public virtual Appointment Appointment { get; set; }

    }
}
