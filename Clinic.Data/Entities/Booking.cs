using Clinic.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    // One booking action. For a group: one booking, one appointment per person.
    public class Booking
    {
        public int Id { get; set; }
        public int ContactPatientId { get; set; }       // receives the emails; may only be an escort
        public int? BookedByUserId { get; set; }        // null = guest; a staff user's id when booked by phone

        public BookingMode Mode { get; set; }
        public BookingStatus Status { get; set; }
        public BookingSource Source { get; set; }

        // Guest bookings: SHA-256 hash of the token in the email link, never the token itself
        [MaxLength(64)] public string? VerificationTokenHash { get; set; }
        public DateTime? VerificationExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; }
        public uint Version { get; set; }               // row version (PostgreSQL xmin), see 8.4

        public Patient ContactPatient { get; set; } = null!;
        public ApplicationUser? BookedByUser { get; set; }
        public List<Appointment> Appointments { get; set; } = new();
        public List<Notification> Notifications { get; set; } = new();
    }
}
