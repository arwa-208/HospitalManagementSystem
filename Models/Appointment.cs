using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HospitalManagementSystem.Models
{
    public class Appointment
    {
        [Key]
        public int Appointment_Id { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public DateTime Time { get; set; }

        [Required]
        public string Status { get; set; }

        [Required]
        public string Appointment_type { get; set; }

        [Required]
        public string Reason { get; set; }

        public Patient Patient { get; set; }

        [ForeignKey("Patient")]
        public int Patient_Id { get; set; }

        public virtual ICollection<Doctor_Appointment> Doctors { get; set; }

        public virtual Medical_Record Medical_Records { get; set; }

        public virtual Billing Billing { get; set; }
    }
}
