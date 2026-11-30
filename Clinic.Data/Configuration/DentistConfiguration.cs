using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class DentistConfiguration : IEntityTypeConfiguration<Dentist>
    {
        public void Configure(EntityTypeBuilder<Dentist> e)
        {
            // One-to-one: HasForeignKey<Dentist> says the FK column lives in dentists, not users.
            // In a one-to-many EF can tell that by itself; in a one-to-one either side could hold it.
            e.HasOne(x => x.User)
                .WithOne(u => u.Dentist)
                .HasForeignKey<Dentist>(x => x.UserId);

            // Unique index on user_id: this is what makes it one login per dentist
            e.HasIndex(x => x.UserId).IsUnique();
        }
    }
}
