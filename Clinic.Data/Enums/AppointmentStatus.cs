using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Enums
{
    // PendingVerification -> Scheduled -> Confirmed -> Completed
    //                                  \-> Cancelled / NoShow
    // Only Cancelled frees the time slot.
    public enum AppointmentStatus
    {
        PendingVerification,
        Scheduled,
        Confirmed,
        Completed,
        Cancelled,
        NoShow
    }
}
