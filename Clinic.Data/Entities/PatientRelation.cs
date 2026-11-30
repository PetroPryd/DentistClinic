using Clinic.Data.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Entities
{
    // "My family": the guardian can book for the dependent and (optionally) see their history
    public class PatientRelation
    {
        public int GuardianPatientId { get; set; }
        public int DependentPatientId { get; set; }
        public Relationship Relationship { get; set; }
        public bool CanBook { get; set; } = true;
        public bool CanViewHistory { get; set; }        // on for children, off for adults until they agree
        public DateTime CreatedAt { get; set; }

        public Patient Guardian { get; set; } = null!;
        public Patient Dependent { get; set; } = null!;
    }
}
