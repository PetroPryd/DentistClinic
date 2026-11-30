using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    public class Procedure
    {
        public int Id { get; set; }
        public int ProcedureCategoryId { get; set; }

        public decimal Price { get; set; }                  // numeric(10,2) via the convention
        public int DurationMinutes { get; set; }
        public int? MinAge { get; set; }                    // e.g. whitening 18+
        public int? MaxAge { get; set; }                    // e.g. sealants for kids
        [MaxLength(500)] public string? ImageUrl { get; set; }
        public bool IsBookableOnline { get; set; } = true;  // false = only staff can book it
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;          // soft delete

        public ProcedureCategory Category { get; set; } = null!;
        public List<ProcedureTranslation> Translations { get; set; } = new();
        public List<ProcedureConflict> Conflicts { get; set; } = new();
    }
}
