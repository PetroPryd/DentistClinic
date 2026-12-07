using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    public class FaqItemTranslation : TranslationBase
    {
        public int FaqItemId { get; set; }
        [MaxLength(300)] public string Question { get; set; } = "";
        public string Answer { get; set; } = "";        // Markdown

        public FaqItem FaqItem { get; set; } = null!;
    }
}
