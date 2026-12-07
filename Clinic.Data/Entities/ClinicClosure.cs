using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    public class ClinicClosure
    {
        public int Id { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        [MaxLength(200)] public string Reason { get; set; } = "";
    }
}
