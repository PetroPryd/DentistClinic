using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class PageContentTranslationConfiguration : IEntityTypeConfiguration<PageContentTranslation>
    {
        public void Configure(EntityTypeBuilder<PageContentTranslation> e)
        {
            // Both key columns are strings: ('home.hero', 'en')
            e.HasKey(x => new { x.PageContentKey, x.LanguageCode });

            e.HasOne(x => x.PageContent)
                .WithMany(p => p.Translations)
                .HasForeignKey(x => x.PageContentKey);

            e.HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey(x => x.LanguageCode);
        }
    }
}
