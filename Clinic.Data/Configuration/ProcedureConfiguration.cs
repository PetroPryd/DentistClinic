using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class ProcedureConfiguration : IEntityTypeConfiguration<Procedure>
    {
        public void Configure(EntityTypeBuilder<Procedure> e)
        {
            // The navigation is called Category, not ProcedureCategory, so EF can't match it
            // to ProcedureCategoryId by name alone. We connect them explicitly.
            e.HasOne(x => x.Category)
                .WithMany(c => c.Procedures)
                .HasForeignKey(x => x.ProcedureCategoryId);

            // The catalog page lists procedures per category in sort order
            e.HasIndex(x => new { x.ProcedureCategoryId, x.SortOrder });

            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_procedures_duration", "duration_minutes > 0");
                t.HasCheckConstraint("ck_procedures_price", "price >= 0");
                t.HasCheckConstraint("ck_procedures_age",
                    "min_age IS NULL OR max_age IS NULL OR min_age <= max_age");
            });
        }
    }
}
