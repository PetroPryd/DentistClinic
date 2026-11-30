using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class WorkingHoursConfiguration : IEntityTypeConfiguration<WorkingHours>
    {
        public void Configure(EntityTypeBuilder<WorkingHours> e)
        {
            e.HasOne(x => x.Dentist)
                .WithMany(d => d.WorkingHours)
                .HasForeignKey(x => x.DentistId);

            // The slot search asks "what are dentist X's hours on a Tuesday?"
            e.HasIndex(x => new { x.DentistId, x.DayOfWeek });

            e.ToTable(t => t.HasCheckConstraint("ck_working_hours_range", "end_time > start_time"));
        }
    }
}
