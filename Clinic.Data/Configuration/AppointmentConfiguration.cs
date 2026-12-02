using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> e)
        {
            e.HasOne(x => x.Booking)
                .WithMany(b => b.Appointments)
                .HasForeignKey(x => x.BookingId);

            e.HasOne(x => x.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(x => x.PatientId);

            e.HasOne(x => x.Dentist)
                .WithMany(d => d.Appointments)
                .HasForeignKey(x => x.DentistId);

            e.HasOne(x => x.CancelledByUser)
                .WithMany()
                .HasForeignKey(x => x.CancelledByUserId);

            // The queries this table will answer most:
            e.HasIndex(x => new { x.DentistId, x.StartsAt });   // a dentist's schedule, the slot search
            e.HasIndex(x => new { x.PatientId, x.StartsAt });   // a patient's history
            e.HasIndex(x => new { x.Status, x.StartsAt });      // admin filters, dashboard

            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_appointments_range", "ends_at > starts_at");
                t.HasCheckConstraint("ck_appointments_price", "total_price >= 0");
            });

            // The overlap rules are added by hand in the migration (8.7): EF can't express them.

            e.Property(x => x.Version)
                .IsRowVersion()
                .HasColumnName("xmin")
                .HasColumnType("xid");
        }
    }
}
