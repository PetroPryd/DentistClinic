using Clinic.Data.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Entities
{
    // "Notify me if this slot / this day frees up"
    public class WaitlistEntry
    {
        public int Id { get; set; }
        public int PatientId { get; set; }              // who gets notified
        public int? DentistId { get; set; }             // null = any dentist
        public DateOnly Date { get; set; }
        public TimeOnly? SlotStart { get; set; }        // null = any time that day
        public int RequiredMinutes { get; set; }        // the whole group's time, so a short gap doesn't trigger it
        public WaitlistStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? NotifiedAt { get; set; }

        public Patient Patient { get; set; } = null!;
        public Dentist? Dentist { get; set; }
    }
}
