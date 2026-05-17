using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HospitalManagementSystem.Models
{
    public class Medical_Record
    {
        [Key]
        public int Record_Id { get; set; }

        [Required]
        public DateTime Visit_date { get; set; }

        [Required]
        public string Diagnosis { get; set; }

        [Required]
        public string Treatment_Plan { get; set; }

        [Required]
        public string Prescribed_Medication { get; set; }

        [Required]
        public string Doctor_Notes { get;set; }

        [Required]
        public bool Follow_Up_Required { get; set; }

        public Doctor Doctor {  get; set; }

        [ForeignKey("Doctor")]
        public int Doctor_Id { get; set; }

        [ForeignKey("Appointment")]
        public int Appointment_Id { get; set; }
        public virtual Appointment Appointment { get; set; }




    }
}
