using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class DentistProcedureConfiguration : IEntityTypeConfiguration<DentistProcedure>
    {
        public void Configure(EntityTypeBuilder<DentistProcedure> e)
        {
            // The pair is the key: a dentist can be linked to a procedure only once
            e.HasKey(x => new { x.DentistId, x.ProcedureId });

            e.HasOne(x => x.Dentist)
                .WithMany(d => d.DentistProcedures)
                .HasForeignKey(x => x.DentistId);

            e.HasOne(x => x.Procedure)
                .WithMany(p => p.DentistProcedures)
                .HasForeignKey(x => x.ProcedureId);
        }
    }
}
