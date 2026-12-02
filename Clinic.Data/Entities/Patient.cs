using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    // A person who is treated, or who books for others.
    // Exists without a login: walk-ins, guest bookings and companions (children) all get a row.
    public class Patient
    {
        public int Id { get; set; }
        public int? UserId { get; set; }                                // null = no account yet

        [MaxLength(100)] public string FirstName { get; set; } = "";
        [MaxLength(100)] public string LastName { get; set; } = "";
        public DateOnly DateOfBirth { get; set; }                       // date only, no time

        // Nullable: a child usually has no contact details of their own
        [MaxLength(200)] public string? Email { get; set; }
        [MaxLength(200)] public string? NormalizedEmail { get; set; }   // lower-case, trimmed: Postgres compares case-sensitively
        [MaxLength(50)] public string? Phone { get; set; }

        [MaxLength(10)] public string PreferredLanguageCode { get; set; } = "hr";
        [MaxLength(11)] public string? Oib { get; set; }                // optional, only if the clinic invoices with it

        public DateTime CreatedAt { get; set; }
        public int? CreatedByUserId { get; set; }                       // staff member who created a walk-in

        // GDPR erasure: name and contacts wiped, treatment history kept
        public bool IsAnonymized { get; set; }
        public DateTime? AnonymizedAt { get; set; }

        public ApplicationUser? User { get; set; }
        public List<PatientRelation> Dependents { get; set; } = new();  // people I manage
        public List<PatientRelation> Guardians { get; set; } = new();   // people who manage me
        public List<ConsentRecord> Consents { get; set; } = new();
        public List<Appointment> Appointments { get; set; } = new();
    }
}
