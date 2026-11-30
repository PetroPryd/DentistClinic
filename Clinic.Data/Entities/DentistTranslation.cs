using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    public class DentistTranslation : TranslationBase
    {
        public int DentistId { get; set; }
        [MaxLength(150)] public string? Specialization { get; set; }   // "Orthodontist"
        [MaxLength(3000)] public string? Bio { get; set; }

        public Dentist Dentist { get; set; } = null!;
    }
}
