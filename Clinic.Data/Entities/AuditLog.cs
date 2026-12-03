using Clinic.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    // GDPR access log: who viewed or changed which patient's data.
    // NO foreign keys and NO navigations on purpose: audit rows must survive anything,
    // even if the user or patient they mention is later anonymized or removed.
    // Error logs go to Serilog, not here.
    public class AuditLog
    {
        public long Id { get; set; }                    // long -> bigint: this table grows fastest
        public DateTime OccurredAt { get; set; }
        public int? UserId { get; set; }
        public AuditAction Action { get; set; }
        [MaxLength(100)] public string EntityType { get; set; } = "";   // "Appointment"
        [MaxLength(50)] public string? EntityId { get; set; }           // "42"
        public int? PatientId { get; set; }             // whose data was touched
        [MaxLength(45)] public string? IpAddress { get; set; }          // 45 = longest IPv6 text form
        public string? Details { get; set; }            // JSON text, stored as jsonb
    }
}
