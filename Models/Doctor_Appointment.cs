using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HospitalManagementSystem.Models
{
    [PrimaryKey(nameof(Doctor_Id),nameof(Appointment_Id))]
    public class Doctor_Appointment
    {
        // FK 1 → points to Doctor
        [ForeignKey("Doctor")]
        public int Doctor_Id { get; set; }
        public virtual Doctor Doctor { get; set; }

        // FK 2 → points to Appointment
        [ForeignKey("Appointment")]
        public int Appointment_Id { get; set; }
        public virtual Appointment Appointment { get; set; }



    }
}
