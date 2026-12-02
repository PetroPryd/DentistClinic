using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Enums
{
    public enum BookingStatus
    {
        PendingVerification,   // guest booking, email link not clicked yet
        Active,
        Cancelled
    }
}
