using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Enums
{
    public enum WaitlistStatus
    {
        Active,      // waiting for a slot
        Notified,    // a matching slot freed up, we told them
        Booked,      // they took it
        Expired,     // the date passed
        Cancelled    // they removed it themselves
    }
}
