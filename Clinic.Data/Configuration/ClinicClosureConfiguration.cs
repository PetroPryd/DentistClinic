using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class ClinicClosureConfiguration : IEntityTypeConfiguration<ClinicClosure>
    {
        public void Configure(EntityTypeBuilder<ClinicClosure> e)
        {
            // The slot search asks "is the clinic closed on this date?"
            e.HasIndex(x => new { x.StartDate, x.EndDate });

            // >= because a one-day closure has the same start and end date
            e.ToTable(t => t.HasCheckConstraint("ck_clinic_closures_range", "end_date >= start_date"));
        }
    }
}
