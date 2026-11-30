using Clinic.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    // Proof of consent. Rows are never edited: withdrawing consent adds a new row with Granted = false.
    public class ConsentRecord
    {
        public int Id { get; set; }
        public int PatientId { get; set; }              // whose data
        public ConsentType Type { get; set; }
        [MaxLength(20)] public string PolicyVersion { get; set; } = "";   // "2026-11"
        public bool Granted { get; set; }
        public DateTime RecordedAt { get; set; }
        public int? RecordedByPatientId { get; set; }   // a guardian consenting for a dependent

        public Patient Patient { get; set; } = null!;
    }
}
