using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Entities
{
    public class FaqItem
    {
        public int Id { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public List<FaqItemTranslation> Translations { get; set; } = new();
    }
}
