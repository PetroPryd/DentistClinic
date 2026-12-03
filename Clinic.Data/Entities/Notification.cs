using Clinic.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    // A queue ("outbox"): rows are planned when something happens (booking, reschedule,
    // cancellation, a freed slot) and sent by the Worker once ScheduledFor has passed.
    public class Notification
    {
        public int Id { get; set; }
        public int RecipientPatientId { get; set; }     // the booking's contact person
        public int? BookingId { get; set; }             // set for booking-related messages
        public int? WaitlistEntryId { get; set; }       // set for "a slot freed up"

        public NotificationType Type { get; set; }
        public NotificationChannel Channel { get; set; }
        [MaxLength(10)] public string LanguageCode { get; set; } = "hr";

        public DateTime ScheduledFor { get; set; }      // send at or after this time
        public NotificationStatus Status { get; set; }
        public int Attempts { get; set; }
        public DateTime? SentAt { get; set; }
        [MaxLength(1000)] public string? LastError { get; set; }

        // The rendered text, kept for the demo "outbox" page and for support questions
        [MaxLength(300)] public string? Subject { get; set; }
        public string? Body { get; set; }

        public DateTime CreatedAt { get; set; }

        public Patient RecipientPatient { get; set; } = null!;
        public Booking? Booking { get; set; }
        public WaitlistEntry? WaitlistEntry { get; set; }
    }
}
