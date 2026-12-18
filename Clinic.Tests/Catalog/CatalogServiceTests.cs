using Clinic.Business.Catalog;
using Clinic.Business.Common;
using Clinic.Data;
using Clinic.Data.Entities;
using Clinic.Tests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Tests.Catalog
{
    [Collection("Database")]
    public class CatalogServiceTests
    {
        private readonly DatabaseFixture _fixture;

        // xUnit passes in the shared fixture
        public CatalogServiceTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        // The ids of the seeded test data, so tests can refer to them
        private record TestCatalog(int CheckupId, int CleaningId, int InactiveId, int HiddenId);

        // A small catalog that covers every rule:
        //  - "Preventive" (active): Check-up (hr+en, sort 2), Cleaning (hr only, sort 1), Old (inactive)
        //  - "Archive" (INACTIVE category): Hidden (active, but its category isn't)
        //  - "Empty" (active, no procedures)
        private static async Task<TestCatalog> SeedAsync(ClinicDbContext db)
        {
            db.Languages.AddRange(
                new Language { Code = "hr", Name = "Croatian", NativeName = "Hrvatski", IsDefault = true, SortOrder = 1 },
                new Language { Code = "en", Name = "English", NativeName = "English", SortOrder = 2 });

            var preventive = new ProcedureCategory
            {
                SortOrder = 1,
                Translations =
            {
                new ProcedureCategoryTranslation { LanguageCode = "hr", Name = "Prevencija" },
                new ProcedureCategoryTranslation { LanguageCode = "en", Name = "Preventive" }
            }
            };
            var archive = new ProcedureCategory { SortOrder = 2, IsActive = false };
            var empty = new ProcedureCategory { SortOrder = 3 };

            var checkup = NewProcedure(preventive, sortOrder: 2, hr: "Pregled", en: "Check-up");
            var cleaning = NewProcedure(preventive, sortOrder: 1, hr: "Čišćenje", en: null);   // no English
            var inactive = NewProcedure(preventive, sortOrder: 3, hr: "Staro", en: "Old");
            inactive.IsActive = false;
            var hidden = NewProcedure(archive, sortOrder: 1, hr: "Skriveno", en: "Hidden");

            db.ProcedureCategories.AddRange(preventive, archive, empty);
            db.Procedures.AddRange(checkup, cleaning, inactive, hidden);
            await db.SaveChangesAsync();

            return new TestCatalog(checkup.Id, cleaning.Id, inactive.Id, hidden.Id);
        }

        private static Procedure NewProcedure(ProcedureCategory category, int sortOrder, string hr, string? en)
        {
            var procedure = new Procedure
            {
                Category = category,
                Price = 50,
                DurationMinutes = 30,
                SortOrder = sortOrder,
                Translations = { new ProcedureTranslation { LanguageCode = "hr", Name = hr } }
            };

            if (en is not null)
                procedure.Translations.Add(new ProcedureTranslation { LanguageCode = "en", Name = en });

            return procedure;
        }

        [Fact]
        public async Task GetCatalog_ShowsOnlyActiveCategoriesAndProcedures()
        {
            // Arrange: own transaction, rolled back when the test ends (no CommitAsync)
            await using var db = _fixture.CreateContext();
            await using var transaction = await db.Database.BeginTransactionAsync();
            var ids = await SeedAsync(db);
            var service = new CatalogService(db);

            // Act
            var catalog = await service.GetCatalogAsync("hr");

            // Assert: only "Preventive"; "Archive" is inactive and "Empty" has no procedures
            var category = Assert.Single(catalog);
            Assert.Equal("Prevencija", category.Name);

            var procedureIds = category.Procedures.Select(p => p.Id).ToList();
            Assert.Contains(ids.CheckupId, procedureIds);
            Assert.Contains(ids.CleaningId, procedureIds);
            Assert.DoesNotContain(ids.InactiveId, procedureIds);
            Assert.DoesNotContain(ids.HiddenId, procedureIds);
        }

        [Fact]
        public async Task GetCatalog_SortsProceduresBySortOrder()
        {
            await using var db = _fixture.CreateContext();
            await using var transaction = await db.Database.BeginTransactionAsync();
            var ids = await SeedAsync(db);
            var service = new CatalogService(db);

            var procedures = (await service.GetCatalogAsync("hr")).Single().Procedures;

            // Cleaning has SortOrder 1, Check-up has 2
            Assert.Equal(new[] { ids.CleaningId, ids.CheckupId }, procedures.Select(p => p.Id));
        }

        [Fact]
        public async Task GetCatalog_UsesTheRequestedLanguage()
        {
            await using var db = _fixture.CreateContext();
            await using var transaction = await db.Database.BeginTransactionAsync();
            var ids = await SeedAsync(db);
            var service = new CatalogService(db);

            var category = (await service.GetCatalogAsync("en")).Single();

            Assert.Equal("Preventive", category.Name);
            Assert.Equal("Check-up", category.Procedures.Single(p => p.Id == ids.CheckupId).Name);
        }

        [Fact]
        public async Task GetCatalog_MissingTranslation_FallsBackToDefaultLanguage()
        {
            await using var db = _fixture.CreateContext();
            await using var transaction = await db.Database.BeginTransactionAsync();
            var ids = await SeedAsync(db);
            var service = new CatalogService(db);

            var category = (await service.GetCatalogAsync("en")).Single();

            // Cleaning has no English translation: shown in Croatian instead of blank
            Assert.Equal("Čišćenje", category.Procedures.Single(p => p.Id == ids.CleaningId).Name);
        }

        [Theory]
        [InlineData("de")]      // a language the clinic doesn't have
        [InlineData(null)]      // no language given at all
        public async Task GetCatalog_UnknownLanguage_UsesDefaultLanguage(string? language)
        {
            await using var db = _fixture.CreateContext();
            await using var transaction = await db.Database.BeginTransactionAsync();
            await SeedAsync(db);
            var service = new CatalogService(db);

            var category = (await service.GetCatalogAsync(language)).Single();

            Assert.Equal("Prevencija", category.Name);
        }

        [Fact]
        public async Task GetProcedure_Active_ReturnsItInTheRequestedLanguage()
        {
            await using var db = _fixture.CreateContext();
            await using var transaction = await db.Database.BeginTransactionAsync();
            var ids = await SeedAsync(db);
            var service = new CatalogService(db);

            var result = await service.GetProcedureAsync(ids.CheckupId, "en");

            Assert.True(result.IsSuccess);
            Assert.Equal("Check-up", result.Value.Name);
            Assert.Equal(50m, result.Value.Price);
        }

        [Fact]
        public async Task GetProcedure_Inactive_ReturnsNotFound()
        {
            await using var db = _fixture.CreateContext();
            await using var transaction = await db.Database.BeginTransactionAsync();
            var ids = await SeedAsync(db);
            var service = new CatalogService(db);

            var result = await service.GetProcedureAsync(ids.InactiveId, "hr");

            Assert.True(result.IsFailure);
            Assert.Equal(ErrorType.NotFound, result.Error!.Type);
        }

        [Fact]
        public async Task GetProcedure_InInactiveCategory_ReturnsNotFound()
        {
            await using var db = _fixture.CreateContext();
            await using var transaction = await db.Database.BeginTransactionAsync();
            var ids = await SeedAsync(db);
            var service = new CatalogService(db);

            // The procedure itself is active, but nobody may book from an archived category
            var result = await service.GetProcedureAsync(ids.HiddenId, "hr");

            Assert.Equal(ErrorType.NotFound, result.Error!.Type);
        }

        [Fact]
        public async Task GetProcedure_DoesNotExist_ReturnsNotFound()
        {
            await using var db = _fixture.CreateContext();
            await using var transaction = await db.Database.BeginTransactionAsync();
            await SeedAsync(db);
            var service = new CatalogService(db);

            var result = await service.GetProcedureAsync(999_999, "hr");

            Assert.Equal("Procedure.NotFound", result.Error!.Code);
        }
    }
}
