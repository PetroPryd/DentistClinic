using Clinic.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Seeding
{
    public partial class DemoDataSeeder
    {
        private async Task SeedCatalogAsync()
        {
            var preventive = AddCategory(1, new Tr("Prevencija", "Preventive care", "Профілактика"));
            var restorative = AddCategory(2, new Tr("Restaurativna stomatologija", "Restorative dentistry", "Відновлювальна стоматологія"));
            var cosmetic = AddCategory(3, new Tr("Estetska stomatologija", "Cosmetic dentistry", "Естетична стоматологія"));
            var surgery = AddCategory(4, new Tr("Oralna kirurgija", "Oral surgery", "Хірургічна стоматологія"));
            var orthodontics = AddCategory(5, new Tr("Ortodoncija", "Orthodontics", "Ортодонтія"));

            AddProcedure("checkup", preventive, price: 40, minutes: 30,
                new Tr("Pregled", "Check-up", "Огляд"),
                new Tr("Pregled zubi i desni te plan daljnjeg liječenja.",
                       "Examination of teeth and gums and a plan for further treatment.",
                       "Огляд зубів і ясен та план подальшого лікування."));

            AddProcedure("cleaning", preventive, price: 60, minutes: 45,
                new Tr("Čišćenje kamenca i poliranje", "Scale and polish", "Чистка зубного каменю та полірування"),
                new Tr("Uklanjanje kamenca i poliranje za zdrave desni.",
                       "Removal of tartar and polishing for healthy gums.",
                       "Видалення зубного каменю та полірування для здорових ясен."));

            AddProcedure("sealing", preventive, price: 30, minutes: 20,
                new Tr("Pečaćenje fisura", "Fissure sealing", "Герметизація фісур"),
                new Tr("Zaštita kutnjaka od karijesa kod djece.",
                       "Protects children's molars against decay.",
                       "Захист молярів від карієсу в дітей."),
                maxAge: 16);

            AddProcedure("filling", restorative, price: 80, minutes: 60,
                new Tr("Kompozitna plomba", "Composite filling", "Композитна пломба"),
                new Tr("Popravak zuba plombom u boji zuba.",
                       "Repairs a tooth with a tooth-coloured filling.",
                       "Відновлення зуба пломбою кольору зуба."));

            AddProcedure("rootcanal", restorative, price: 300, minutes: 90,
                new Tr("Liječenje korijenskog kanala", "Root canal treatment", "Лікування кореневих каналів"),
                new Tr("Liječenje upaljenog živca zuba. Termin se dogovara nakon pregleda.",
                       "Treatment of an inflamed tooth nerve. Booked after a check-up.",
                       "Лікування запаленого нерва зуба. Запис після огляду."),
                bookableOnline: false);

            AddProcedure("whitening", cosmetic, price: 250, minutes: 60,
                new Tr("Izbjeljivanje zubi", "Teeth whitening", "Відбілювання зубів"),
                new Tr("Profesionalno izbjeljivanje u ordinaciji.",
                       "Professional in-clinic whitening.",
                       "Професійне відбілювання в клініці."),
                minAge: 18);

            AddProcedure("extraction", surgery, price: 90, minutes: 45,
                new Tr("Vađenje zuba", "Tooth extraction", "Видалення зуба"),
                new Tr("Vađenje zuba uz lokalnu anesteziju.",
                       "Tooth removal under local anaesthetic.",
                       "Видалення зуба під місцевою анестезією."));

            AddProcedure("orthoconsult", orthodontics, price: 50, minutes: 30,
                new Tr("Ortodontske konzultacije", "Orthodontic consultation", "Консультація ортодонта"),
                new Tr("Procjena položaja zubi i plan ortodontske terapije.",
                       "Assessment of tooth alignment and an orthodontic treatment plan.",
                       "Оцінка положення зубів і план ортодонтичного лікування."));

            // Saving assigns the ids, which the conflict below needs
            await _db.SaveChangesAsync();

            // Whitening and extraction can't be done in the same visit.
            // Stored once per pair, smaller id first (the check constraint from step 5 enforces it).
            var whitening = _procedures["whitening"];
            var extraction = _procedures["extraction"];
            _db.ProcedureConflicts.Add(new ProcedureConflict
            {
                ProcedureId = Math.Min(whitening.Id, extraction.Id),
                ConflictsWithProcedureId = Math.Max(whitening.Id, extraction.Id)
            });

            await _db.SaveChangesAsync();
        }

        private ProcedureCategory AddCategory(int sortOrder, Tr name)
        {
            var category = new ProcedureCategory
            {
                SortOrder = sortOrder,
                Translations = Translate(name, (lang, n) =>
                    new ProcedureCategoryTranslation { LanguageCode = lang, Name = n })
            };

            _db.ProcedureCategories.Add(category);
            return category;
        }

        private void AddProcedure(string key, ProcedureCategory category, decimal price, int minutes,
            Tr name, Tr description, int? minAge = null, int? maxAge = null, bool bookableOnline = true)
        {
            var procedure = new Procedure
            {
                Category = category,                 // navigation: EF fills procedure_category_id on save
                Price = price,
                DurationMinutes = minutes,
                MinAge = minAge,
                MaxAge = maxAge,
                IsBookableOnline = bookableOnline,
                SortOrder = _procedures.Count + 1,
                Translations = Translate(name, description, (lang, n, d) =>
                    new ProcedureTranslation { LanguageCode = lang, Name = n, Description = d })
            };

            _db.Procedures.Add(procedure);
            _procedures[key] = procedure;
        }
    }
}
