using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    // One thing done in the visit, optionally on one tooth
    public class TreatmentItem
    {
        public int Id { get; set; }
        public int TreatmentRecordId { get; set; }
        public int ProcedureId { get; set; }

        // FDI number: first digit = quadrant (1-4 permanent teeth, 5-8 baby teeth),
        // second digit = position from the front. 36 = lower-left first molar.
        // null = not tooth-specific (cleaning, checkup). short -> smallint in PostgreSQL.
        public short? ToothNumber { get; set; }
        [MaxLength(1000)] public string? Notes { get; set; }

        public TreatmentRecord TreatmentRecord { get; set; } = null!;
        public Procedure Procedure { get; set; } = null!;
    }
}
