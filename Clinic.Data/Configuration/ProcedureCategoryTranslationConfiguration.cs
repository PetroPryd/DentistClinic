using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class ProcedureCategoryTranslationConfiguration : IEntityTypeConfiguration<ProcedureCategoryTranslation>
    {
        public void Configure(EntityTypeBuilder<ProcedureCategoryTranslation> e)
        {
            // Composite key: one name per category per language
            e.HasKey(x => new { x.ProcedureCategoryId, x.LanguageCode });

            e.HasOne(x => x.ProcedureCategory)
                .WithMany(c => c.Translations)
                .HasForeignKey(x => x.ProcedureCategoryId);

            e.HasOne(x => x.Language)
                .WithMany()                         // Language has no list of translations
                .HasForeignKey(x => x.LanguageCode);
        }
    }
}
