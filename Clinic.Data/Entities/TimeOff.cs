using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    public class TimeOff
    {
        public int Id { get; set; }
        public int DentistId { get; set; }
        public DateTime StartsAt { get; set; }
        public DateTime EndsAt { get; set; }
        [MaxLength(200)] public string? Reason { get; set; }

        public Dentist Dentist { get; set; } = null!;
    }
}
