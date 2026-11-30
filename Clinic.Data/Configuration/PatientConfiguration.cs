using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> e)
        {
            // Optional one-to-one: UserId is int?, so a patient may exist without a login
            e.HasOne(x => x.User)
                .WithOne(u => u.Patient)
                .HasForeignKey<Patient>(x => x.UserId);

            // One patient per login. PostgreSQL allows many NULLs in a unique index,
            // so patients without a login don't collide.
            e.HasIndex(x => x.UserId).IsUnique();

            // Lookups: matching a guest booking to an existing patient, admin search
            e.HasIndex(x => x.NormalizedEmail);
            e.HasIndex(x => x.Phone);
            e.HasIndex(x => new { x.LastName, x.FirstName });

            // OIB is exactly 11 digits (~ is PostgreSQL's regex match)
            e.ToTable(t => t.HasCheckConstraint("ck_patients_oib", "oib IS NULL OR oib ~ '^[0-9]{11}$'"));
        }
    }
}
