using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class TreatmentItemConfiguration : IEntityTypeConfiguration<TreatmentItem>
    {
        public void Configure(EntityTypeBuilder<TreatmentItem> e)
        {
            e.HasOne(x => x.TreatmentRecord)
                .WithMany(r => r.Items)
                .HasForeignKey(x => x.TreatmentRecordId);

            e.HasOne(x => x.Procedure)
                .WithMany()
                .HasForeignKey(x => x.ProcedureId);

            // "Full history of tooth 36"
            e.HasIndex(x => x.ToothNumber);

            // Valid FDI numbers only:
            //   permanent teeth 11-18, 21-28, 31-38, 41-48  (quadrant 1-4, position 1-8)
            //   baby teeth      51-55, 61-65, 71-75, 81-85  (quadrant 5-8, position 1-5)
            // In SQL, tooth_number / 10 is integer division (36 / 10 = 3), % 10 is the remainder (6).
            e.ToTable(t => t.HasCheckConstraint("ck_treatment_items_tooth",
                "tooth_number IS NULL " +
                "OR (tooth_number / 10 BETWEEN 1 AND 4 AND tooth_number % 10 BETWEEN 1 AND 8) " +
                "OR (tooth_number / 10 BETWEEN 5 AND 8 AND tooth_number % 10 BETWEEN 1 AND 5)"));
        }
    }
}
