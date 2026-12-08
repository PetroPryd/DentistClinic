using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Seeding
{
    // Bound from the "Seed" configuration section.
    // AdminEmail / AdminPassword come from user secrets (never appsettings: the repo is public).
    public class SeedOptions
    {
        public const string SectionName = "Seed";

        public string? AdminEmail { get; set; }
        public string? AdminPassword { get; set; }
        public bool DemoData { get; set; }


        // Password for every demo account (dentists, demo patient).
        // The demo site will show it with the "Try as dentist / patient" buttons (step 38).
        public string? DemoPassword { get; set; }
    }
}
