using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Enums
{
    // Pending -> Sending -> Sent
    //                   \-> Failed (after 3 attempts)
    // Skipped   = no longer relevant when its time came (e.g. appointment already started)
    // Cancelled = the appointment was cancelled or rescheduled before it was sent
    public enum NotificationStatus
    {
        Pending,
        Sending,
        Sent,
        Failed,
        Skipped,
        Cancelled
    }
}
