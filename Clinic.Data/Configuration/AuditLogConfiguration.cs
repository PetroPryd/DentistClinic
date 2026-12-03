using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> e)
        {
            // jsonb = JSON stored in a binary format PostgreSQL can query inside: details->>'field'
            e.Property(x => x.Details).HasColumnType("jsonb");

            e.HasIndex(x => new { x.PatientId, x.OccurredAt });   // "who accessed this patient's data?"
            e.HasIndex(x => new { x.UserId, x.OccurredAt });      // "what did this staff member do?"
        }
    }
}
