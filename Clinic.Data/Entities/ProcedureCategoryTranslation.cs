using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    public class ProcedureCategoryTranslation : TranslationBase
    {
        public int ProcedureCategoryId { get; set; }
        [MaxLength(150)] public string Name { get; set; } = "";
        [MaxLength(1000)] public string? Description { get; set; }

        public ProcedureCategory ProcedureCategory { get; set; } = null!;
    }
}
