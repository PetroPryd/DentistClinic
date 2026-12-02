using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> e)
        {
            // WithMany() without a collection: Patient has no "bookings I'm the contact for" list
            e.HasOne(x => x.ContactPatient)
                .WithMany()
                .HasForeignKey(x => x.ContactPatientId);

            e.HasOne(x => x.BookedByUser)
                .WithMany()
                .HasForeignKey(x => x.BookedByUserId);

            // The verification link looks the booking up by token hash; it must be unique.
            // (A unique index allows many NULLs in PostgreSQL, so bookings without a token don't collide.)
            e.HasIndex(x => x.VerificationTokenHash).IsUnique();

            // The worker finds unverified bookings whose time ran out
            e.HasIndex(x => new { x.Status, x.VerificationExpiresAt });

            // Map Version to PostgreSQL's hidden xmin column (row version)
            e.Property(x => x.Version)
                .IsRowVersion()
                .HasColumnName("xmin")      // explicit, so the snake_case convention doesn't rename it to "version"
                .HasColumnType("xid");
        }
    }
}
