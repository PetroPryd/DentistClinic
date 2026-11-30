using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Entities
{
    // Weekly template: "Mondays 08:00–14:00". Several rows per day = split shift.
    public class WorkingHours
    {
        public int Id { get; set; }
        public int DentistId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }    // .NET enum: Sunday = 0 ... Saturday = 6
        public TimeOnly StartTime { get; set; }     // time of day only, no date
        public TimeOnly EndTime { get; set; }

        public Dentist Dentist { get; set; } = null!;
    }
}
