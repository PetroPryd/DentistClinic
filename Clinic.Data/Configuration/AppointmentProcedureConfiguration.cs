using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class AppointmentProcedureConfiguration : IEntityTypeConfiguration<AppointmentProcedure>
    {
        public void Configure(EntityTypeBuilder<AppointmentProcedure> e)
        {
            e.HasKey(x => new { x.AppointmentId, x.ProcedureId });

            e.HasOne(x => x.Appointment)
                .WithMany(a => a.Procedures)
                .HasForeignKey(x => x.AppointmentId);

            e.HasOne(x => x.Procedure)
                .WithMany()
                .HasForeignKey(x => x.ProcedureId);

            e.ToTable(t => t.HasCheckConstraint("ck_appointment_procedures_values",
                "price_at_booking >= 0 AND duration_at_booking > 0"));
        }
    }
}
