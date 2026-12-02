using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    public class Dentist
    {
        public int Id { get; set; }
        public int UserId { get; set; }                         // the login (unique: one-to-one)

        [MaxLength(50)] public string? Title { get; set; }      // "dr. med. dent."
        [MaxLength(500)] public string? PhotoUrl { get; set; }
        [MaxLength(9)] public string CalendarColor { get; set; } = "#4F8EF7";
        public bool TreatsChildren { get; set; } = true;
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;              // soft delete

        public ApplicationUser User { get; set; } = null!;
        public List<DentistTranslation> Translations { get; set; } = new();
        public List<DentistProcedure> DentistProcedures { get; set; } = new();
        public List<WorkingHours> WorkingHours { get; set; } = new();
        public List<TimeOff> TimeOff { get; set; } = new();
        public List<Appointment> Appointments { get; set; } = new();
    }
}
