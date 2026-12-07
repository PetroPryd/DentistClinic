using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    public class PageContentTranslation : TranslationBase
    {
        [MaxLength(100)] public string PageContentKey { get; set; } = "";
        [MaxLength(200)] public string Title { get; set; } = "";
        public string Body { get; set; } = "";          // Markdown, written by the admin

        public PageContent PageContent { get; set; } = null!;
    }
}
