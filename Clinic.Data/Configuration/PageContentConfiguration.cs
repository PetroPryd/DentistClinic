using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Configuration
{
    public class PageContentConfiguration : IEntityTypeConfiguration<PageContent>
    {
        public void Configure(EntityTypeBuilder<PageContent> e)
        {
            // The property is called Key, not Id, so EF doesn't recognise it as the
            // primary key by convention. We say so explicitly.
            e.HasKey(x => x.Key);
        }
    }
}
