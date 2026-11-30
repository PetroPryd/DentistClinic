using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    public abstract class TranslationBase
    {
        [MaxLength(10)] public string LanguageCode { get; set; } = "";
        public Language Language { get; set; } = null!;
    }
}
