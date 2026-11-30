using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class DentistTranslationConfiguration : IEntityTypeConfiguration<DentistTranslation>
    {
        public void Configure(EntityTypeBuilder<DentistTranslation> e)
        {
            e.HasKey(x => new { x.DentistId, x.LanguageCode });

            e.HasOne(x => x.Dentist)
                .WithMany(d => d.Translations)
                .HasForeignKey(x => x.DentistId);

            e.HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey(x => x.LanguageCode);
        }
    }
}
