using Clinic.Business.Common;
using Clinic.Data;
using Clinic.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Clinic.Business.Catalog
{
    // Public, read-only view of what the clinic offers, in the visitor's language.
    public class CatalogService
    {
        private readonly ClinicDbContext _db;

        public CatalogService(ClinicDbContext db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<CategoryDto>> GetCatalogAsync(string? languageCode)
        {
            var (language, fallback) = await ResolveLanguagesAsync(languageCode);

            // every visible procedure, already translated
            var procedures = await _db.Procedures
                .AsNoTracking()
                .Where(p => p.IsActive && p.Category.IsActive)
                .OrderBy(p => p.SortOrder)
                .Select(ToProcedureDto(language, fallback))
                .ToListAsync();

            // Query 2: the active categories, translated the same way
            var categories = await _db.ProcedureCategories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.SortOrder)
                .Select(c => new
                {
                    c.Id,
                    Name = c.Translations.Any(t => t.LanguageCode == language)
                        ? c.Translations.Where(t => t.LanguageCode == language).Select(t => t.Name).First()
                        : c.Translations.Where(t => t.LanguageCode == fallback).Select(t => t.Name).FirstOrDefault(),
                    Description = c.Translations.Any(t => t.LanguageCode == language)
                        ? c.Translations.Where(t => t.LanguageCode == language).Select(t => t.Description).First()
                        : c.Translations.Where(t => t.LanguageCode == fallback).Select(t => t.Description).FirstOrDefault()
                })
                .ToListAsync();

            // Put them together in memory. A lookup = a dictionary where one key has many values.
            var proceduresByCategory = procedures.ToLookup(p => p.CategoryId);

            return categories
                .Where(c => proceduresByCategory[c.Id].Any())          // hide empty categories
                .Select(c => new CategoryDto(c.Id, c.Name ?? "", c.Description, proceduresByCategory[c.Id].ToList()))
                .ToList();
        }

        public async Task<Result<ProcedureDto>> GetProcedureAsync(int id, string? languageCode)
        {
            var (language, fallback) = await ResolveLanguagesAsync(languageCode);

            var procedure = await _db.Procedures
                .AsNoTracking()
                .Where(p => p.Id == id && p.IsActive && p.Category.IsActive)
                .Select(ToProcedureDto(language, fallback))
                .FirstOrDefaultAsync();

            if (procedure is null)
                return Error.NotFound("Procedure.NotFound", $"Procedure {id} does not exist or is not available.");

            return procedure;
        }

        // Which language to show, and which to fall back to.
        private async Task<(string Language, string Fallback)> ResolveLanguagesAsync(string? requested)
        {
            var enabled = await _db.Languages
                .AsNoTracking()
                .Where(l => l.IsEnabled)
                .Select(l => new { l.Code, l.IsDefault })
                .ToListAsync();

            var fallback = enabled.FirstOrDefault(l => l.IsDefault)?.Code
                           ?? enabled.FirstOrDefault()?.Code
                           ?? "hr";

            var language = enabled.Any(l => l.Code == requested) ? requested! : fallback;
            return (language, fallback);
        }

        // A reusable projection: Procedure (entity, all languages) -> ProcedureDto (one language).
        // It's an Expression, not a normal function, so EF can turn it into SQL
        // instead of loading every translation into memory.
        private static Expression<Func<Procedure, ProcedureDto>> ToProcedureDto(string language, string fallback) =>
            p => new ProcedureDto(
                p.Id,
                p.ProcedureCategoryId,
                // Name and description come from the SAME translation row, so a page never
                // shows an English name with a Croatian description.
                (p.Translations.Any(t => t.LanguageCode == language)
                    ? p.Translations.Where(t => t.LanguageCode == language).Select(t => t.Name).First()
                    : p.Translations.Where(t => t.LanguageCode == fallback).Select(t => t.Name).FirstOrDefault()) ?? "",
                p.Translations.Any(t => t.LanguageCode == language)
                    ? p.Translations.Where(t => t.LanguageCode == language).Select(t => t.Description).First()
                    : p.Translations.Where(t => t.LanguageCode == fallback).Select(t => t.Description).FirstOrDefault(),
                p.Price,
                p.DurationMinutes,
                p.MinAge,
                p.MaxAge,
                p.ImageUrl,
                p.IsBookableOnline);
    }
}
