using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class PatientRelationConfiguration : IEntityTypeConfiguration<PatientRelation>
    {
        public void Configure(EntityTypeBuilder<PatientRelation> e)
        {
            e.HasKey(x => new { x.GuardianPatientId, x.DependentPatientId });

            // Two foreign keys to patients: each one paired with its own collection.
            // Guardian side: "the people I manage" (Dependents)
            e.HasOne(x => x.Guardian)
                .WithMany(p => p.Dependents)
                .HasForeignKey(x => x.GuardianPatientId);

            // Dependent side: "the people who manage me" (Guardians)
            e.HasOne(x => x.Dependent)
                .WithMany(p => p.Guardians)
                .HasForeignKey(x => x.DependentPatientId);

            // The key starts with guardian_patient_id; this covers "who manages patient X?"
            e.HasIndex(x => x.DependentPatientId);

            e.ToTable(t => t.HasCheckConstraint("ck_patient_relations_not_self",
                "guardian_patient_id <> dependent_patient_id"));
        }
    }
}
