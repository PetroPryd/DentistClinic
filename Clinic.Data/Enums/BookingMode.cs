using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Enums
{
    public enum BookingMode
    {
        Single,       // one person
        Sequential,   // group, same dentist, one after another
        Parallel      // group, same time, different dentists
    }
}
