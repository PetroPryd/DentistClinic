using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Enums
{
    public enum NotificationType
    {
        BookingVerification,     // guest: "click to confirm your booking"
        BookingConfirmation,     // "your appointment is booked" (+ .ics)
        FirstReminder,           // default 24h before (ClinicSettings.FirstReminderHours)
        SecondReminder,          // default 1h before  (ClinicSettings.SecondReminderHours)
        Cancellation,
        Rescheduled,
        WaitlistSlotAvailable,
        AccountInvite            // "create your patient account"
    }
}
