using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class WaitlistEntryConfiguration : IEntityTypeConfiguration<WaitlistEntry>
    {
        public void Configure(EntityTypeBuilder<WaitlistEntry> e)
        {
            e.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId);

            e.HasOne(x => x.Dentist)
                .WithMany()
                .HasForeignKey(x => x.DentistId);

            e.HasIndex(x => new { x.Date, x.Status });          // "who is waiting for this day?"
            e.HasIndex(x => new { x.PatientId, x.Status });     // "how many active entries does this patient have?"

            e.ToTable(t => t.HasCheckConstraint("ck_waitlist_entries_required_minutes", "required_minutes > 0"));
        }
    }
}
