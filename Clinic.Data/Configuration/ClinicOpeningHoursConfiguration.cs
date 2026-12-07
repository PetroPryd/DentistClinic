using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class ClinicOpeningHoursConfiguration : IEntityTypeConfiguration<ClinicOpeningHours>
    {
        public void Configure(EntityTypeBuilder<ClinicOpeningHours> e)
        {
            e.HasIndex(x => x.DayOfWeek);
            e.ToTable(t => t.HasCheckConstraint("ck_clinic_opening_hours_range", "closes > opens"));
        }
    }
}
