using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Clinic.Data.Entities
{
    // An admin-editable text block, found by a key the code knows: "home.hero", "privacy.policy"
    public class PageContent
    {
        [MaxLength(100)] public string Key { get; set; } = "";
        [MaxLength(500)] public string? ImageUrl { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<PageContentTranslation> Translations { get; set; } = new();
    }
}
