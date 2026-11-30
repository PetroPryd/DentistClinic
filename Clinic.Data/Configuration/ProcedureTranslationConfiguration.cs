using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class ProcedureTranslationConfiguration : IEntityTypeConfiguration<ProcedureTranslation>
    {
        public void Configure(EntityTypeBuilder<ProcedureTranslation> e)
        {
            e.HasKey(x => new { x.ProcedureId, x.LanguageCode });

            e.HasOne(x => x.Procedure)
                .WithMany(p => p.Translations)
                .HasForeignKey(x => x.ProcedureId);

            e.HasOne(x => x.Language)
                .WithMany()
                .HasForeignKey(x => x.LanguageCode);
        }
    }
}
