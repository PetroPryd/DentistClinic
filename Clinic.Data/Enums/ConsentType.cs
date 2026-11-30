using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Enums
{
    public enum ConsentType
    {
        PrivacyPolicy,
        TermsOfService,
        DependentDataSharing,   // a guardian sharing a child's / parent's data
        SmsReminders,
        MarketingEmails
    }
}
