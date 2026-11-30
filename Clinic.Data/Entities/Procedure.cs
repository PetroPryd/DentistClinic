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

        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
        public int? MinAge { get; set; }
        public int? MaxAge { get; set; }
        [MaxLength(500)] public string? ImageUrl { get; set; }
        public bool IsBookableOnline { get; set; } = true;
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public ProcedureCategory Category { get; set; } = null!;
        public List<ProcedureTranslation> Translations { get; set; } = new();
        public List<ProcedureConflict> Conflicts { get; set; } = new();
        public List<DentistProcedure> DentistProcedures { get; set; } = new();   // who performs it
    }
}
