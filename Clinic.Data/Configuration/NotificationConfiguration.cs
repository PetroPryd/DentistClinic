using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> e)
        {
            e.HasOne(x => x.RecipientPatient)
                .WithMany()
                .HasForeignKey(x => x.RecipientPatientId);

            // Optional FKs: int? BookingId / int? WaitlistEntryId -> nullable columns
            e.HasOne(x => x.Booking)
                .WithMany(b => b.Notifications)
                .HasForeignKey(x => x.BookingId);

            e.HasOne(x => x.WaitlistEntry)
                .WithMany()
                .HasForeignKey(x => x.WaitlistEntryId);

            // The Worker asks every minute: WHERE status = 'Pending' AND scheduled_for <= now
            e.HasIndex(x => new { x.Status, x.ScheduledFor });

            // Never two PENDING reminders of the same type and channel for one booking.
            // A partial unique index: it only covers rows matching the filter, so old
            // Sent / Cancelled rows don't count. This protects against a reschedule
            // that forgets to cancel the old reminders before planning new ones.
            e.HasIndex(x => new { x.BookingId, x.Type, x.Channel })
                .IsUnique()
                .HasFilter("status = 'Pending' AND booking_id IS NOT NULL");
        }
    }
}
