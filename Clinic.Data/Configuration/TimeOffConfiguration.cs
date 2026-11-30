using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class TimeOffConfiguration : IEntityTypeConfiguration<TimeOff>
    {
        public void Configure(EntityTypeBuilder<TimeOff> e)
        {
            e.HasOne(x => x.Dentist)
                .WithMany(d => d.TimeOff)
                .HasForeignKey(x => x.DentistId);

            e.HasIndex(x => new { x.DentistId, x.StartsAt });

            e.ToTable(t => t.HasCheckConstraint("ck_time_off_range", "ends_at > starts_at"));
        }
    }
}
