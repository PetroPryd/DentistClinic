using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    public class ProcedureTranslation : TranslationBase
    {
        public int ProcedureId { get; set; }
        [MaxLength(150)] public string Name { get; set; } = "";
        [MaxLength(2000)] public string? Description { get; set; }

        public Procedure Procedure { get; set; } = null!;
    }
}
