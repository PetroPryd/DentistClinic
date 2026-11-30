using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class ConsentRecordConfiguration : IEntityTypeConfiguration<ConsentRecord>
    {
        public void Configure(EntityTypeBuilder<ConsentRecord> e)
        {
            e.HasOne(x => x.Patient)
                .WithMany(p => p.Consents)
                .HasForeignKey(x => x.PatientId);

            // "What is this patient's latest SmsReminders consent?" = newest row per type
            e.HasIndex(x => new { x.PatientId, x.Type, x.RecordedAt });
        }
    }
}
