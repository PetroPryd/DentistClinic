using Clinic.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int PatientId { get; set; }              // who is treated
        public int DentistId { get; set; }

        // Clinic-local time. Not called Start/End: END is a reserved word in PostgreSQL.
        public DateTime StartsAt { get; set; }
        public DateTime EndsAt { get; set; }

        public AppointmentStatus Status { get; set; }
        public decimal TotalPrice { get; set; }         // sum of the snapshot prices
        [MaxLength(1000)] public string? PatientNote { get; set; }   // "Strong pain, lower left"

        public DateTime CreatedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public int? CancelledByUserId { get; set; }
        [MaxLength(500)] public string? CancellationReason { get; set; }

        public uint Version { get; set; }               // row version (PostgreSQL xmin)

        public Booking Booking { get; set; } = null!;
        public Patient Patient { get; set; } = null!;
        public Dentist Dentist { get; set; } = null!;
        public ApplicationUser? CancelledByUser { get; set; }
        public List<AppointmentProcedure> Procedures { get; set; } = new();
        public TreatmentRecord? TreatmentRecord { get; set; }     // null until the dentist writes it
    }
}
