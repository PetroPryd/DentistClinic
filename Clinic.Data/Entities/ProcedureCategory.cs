using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Entities
{
    public class ProcedureCategory
    {
        public int Id { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;      // soft delete

        public List<ProcedureCategoryTranslation> Translations { get; set; } = new();
        public List<Procedure> Procedures { get; set; } = new();
    }
}
