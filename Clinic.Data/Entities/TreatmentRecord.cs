using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Entities
{
    // What was actually done, written by the dentist after a completed appointment.
    // Exactly one record per appointment (one-to-one).
    public class TreatmentRecord
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public int DentistId { get; set; }
        public string? Notes { get; set; }              // free text for the whole visit (no MaxLength = text)
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public Appointment Appointment { get; set; } = null!;
        public Dentist Dentist { get; set; } = null!;
        public List<TreatmentItem> Items { get; set; } = new();
    }
}
