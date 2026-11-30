using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Entities
{
    // Two procedures that can't be done in the same visit.
    // Each pair is stored once, smaller id first.
    public class ProcedureConflict
    {
        public int ProcedureId { get; set; }
        public int ConflictsWithProcedureId { get; set; }

        public Procedure Procedure { get; set; } = null!;
        public Procedure ConflictsWith { get; set; } = null!;
    }
}
