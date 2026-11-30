using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Entities
{
    public class DentistProcedure
    {
        public int DentistId { get; set; }
        public int ProcedureId { get; set; }

        public Dentist Dentist { get; set; } = null!;
        public Procedure Procedure { get; set; } = null!;
    }
}
