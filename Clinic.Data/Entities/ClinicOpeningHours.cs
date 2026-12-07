using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Entities
{
    public class ClinicOpeningHours
    {
        public int Id { get; set; }
        public DayOfWeek DayOfWeek { get; set; }    // Sunday = 0 ... Saturday = 6
        public TimeOnly Opens { get; set; }
        public TimeOnly Closes { get; set; }
    }
}
