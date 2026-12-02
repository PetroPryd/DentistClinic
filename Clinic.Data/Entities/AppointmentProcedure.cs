using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Entities
{
    // Price and duration are COPIED from procedures at booking time,
    // so a later price change never rewrites an old appointment.
    public class AppointmentProcedure
    {
        public int AppointmentId { get; set; }
        public int ProcedureId { get; set; }
        public decimal PriceAtBooking { get; set; }
        public int DurationAtBooking { get; set; }

        public Appointment Appointment { get; set; } = null!;
        public Procedure Procedure { get; set; } = null!;
    }
}
