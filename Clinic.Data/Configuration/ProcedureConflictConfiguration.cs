using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class ProcedureConflictConfiguration : IEntityTypeConfiguration<ProcedureConflict>
    {
        public void Configure(EntityTypeBuilder<ProcedureConflict> e)
        {
            e.HasKey(x => new { x.ProcedureId, x.ConflictsWithProcedureId });

            // Two foreign keys to the same table: EF can't guess which navigation belongs
            // to which column, so each pair is spelled out.
            e.HasOne(x => x.Procedure)
                .WithMany(p => p.Conflicts)
                .HasForeignKey(x => x.ProcedureId);

            e.HasOne(x => x.ConflictsWith)
                .WithMany()
                .HasForeignKey(x => x.ConflictsWithProcedureId);

            // Store each pair once: (3, 7) is allowed, (7, 3) isn't, and neither is (3, 3)
            e.ToTable(t => t.HasCheckConstraint("ck_procedure_conflicts_order",
                "procedure_id < conflicts_with_procedure_id"));
        }
    }
}
