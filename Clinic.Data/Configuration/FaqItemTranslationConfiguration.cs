using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class FaqItemTranslationConfiguration : IEntityTypeConfiguration<FaqItemTranslation>
    {
        public void Configure(EntityTypeBuilder<FaqItemTranslation> e)
        {
            e.HasKey(x => new { x.FaqItemId, x.LanguageCode });

            e.HasOne(x => x.FaqItem)
                .WithMany(f => f.Translations)
                .HasForeignKey(x => x.FaqItemId);

            e.HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey(x => x.LanguageCode);
        }
    }
}
