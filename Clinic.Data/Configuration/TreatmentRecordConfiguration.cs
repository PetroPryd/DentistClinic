using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class TreatmentRecordConfiguration : IEntityTypeConfiguration<TreatmentRecord>
    {
        public void Configure(EntityTypeBuilder<TreatmentRecord> e)
        {
            // Required one-to-one: the FK lives in treatment_records and is NOT nullable
            e.HasOne(x => x.Appointment)
                .WithOne(a => a.TreatmentRecord)
                .HasForeignKey<TreatmentRecord>(x => x.AppointmentId);

            // One record per appointment
            e.HasIndex(x => x.AppointmentId).IsUnique();

            e.HasOne(x => x.Dentist)
                .WithMany()
                .HasForeignKey(x => x.DentistId);
        }
    }
}
