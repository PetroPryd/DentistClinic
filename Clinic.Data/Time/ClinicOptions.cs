using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Time
{
    // Bound from the "Clinic" configuration section (appsettings.json).
    // Set once per deployment; never changed after data exists.
    public class ClinicOptions
    {
        public const string SectionName = "Clinic";

        // IANA time zone id. Works on Windows (.NET uses ICU) and on Linux.
        public string TimeZoneId { get; set; } = "Europe/Zagreb";
    }
}
