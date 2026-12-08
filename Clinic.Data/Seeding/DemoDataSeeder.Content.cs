using Clinic.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Seeding
{
    public partial class DemoDataSeeder
    {
        private async Task SeedClinicCalendarAsync()
        {
            // Open Monday to Friday, 08:00-19:00
            for (var day = DayOfWeek.Monday; day <= DayOfWeek.Friday; day++)
            {
                _db.ClinicOpeningHours.Add(new ClinicOpeningHours
                {
                    DayOfWeek = day,
                    Opens = new TimeOnly(8, 0),
                    Closes = new TimeOnly(19, 0)
                });
            }

            // Public holidays this year and next
            foreach (var year in new[] { _today.Year, _today.Year + 1 })
            {
                AddClosure(new DateOnly(year, 1, 1), new DateOnly(year, 1, 1), "Nova godina");
                AddClosure(new DateOnly(year, 1, 6), new DateOnly(year, 1, 6), "Sveta tri kralja");
                AddClosure(new DateOnly(year, 12, 25), new DateOnly(year, 12, 26), "Božić");
            }

            await _db.SaveChangesAsync();
        }

        private void AddClosure(DateOnly start, DateOnly end, string reason)
        {
            _db.ClinicClosures.Add(new ClinicClosure { StartDate = start, EndDate = end, Reason = reason });

            // Remember every closed day, so Workday() skips them
            for (var day = start; day <= end; day = day.AddDays(1))
                _closedDays.Add(day);
        }

        private async Task SeedPageContentAsync()
        {
            AddPage("home.hero",
                new Tr("Vaš osmijeh u sigurnim rukama",
                       "Your smile in safe hands",
                       "Ваша усмішка в надійних руках"),
                new Tr("Moderna stomatologija u centru Zagreba. Rezervirajte termin online u nekoliko klikova.",
                       "Modern dentistry in the centre of Zagreb. Book an appointment online in a few clicks.",
                       "Сучасна стоматологія в центрі Загреба. Запишіться на прийом онлайн за кілька кліків."));

            AddPage("home.about",
                new Tr("O nama", "About us", "Про нас"),
                new Tr("Tim od tri stomatologa brine o cijeloj obitelji – od prvog pregleda djeteta do složenih zahvata.",
                       "A team of three dentists caring for the whole family, from a child's first check-up to complex treatments.",
                       "Команда з трьох стоматологів піклується про всю родину – від першого огляду дитини до складних процедур."));

            AddPage("contact.intro",
                new Tr("Kontakt", "Contact", "Контакти"),
                new Tr("Pronađite nas, nazovite ili rezervirajte termin online.",
                       "Find us, call us or book online.",
                       "Знайдіть нас, зателефонуйте або запишіться онлайн."));

            AddPage("privacy.policy",
                new Tr("Pravila privatnosti", "Privacy policy", "Політика конфіденційності"),
                new Tr("Ovo je demo stranica. Podaci koje unesete služe samo za prikaz i brišu se svake noći.",
                       "This is a demo site. Data you enter is for demonstration only and is deleted every night.",
                       "Це демонстраційний сайт. Введені дані використовуються лише для демонстрації та щоночі видаляються."));

            await _db.SaveChangesAsync();
        }

        private void AddPage(string key, Tr title, Tr body) =>
            _db.PageContents.Add(new PageContent
            {
                Key = key,
                UpdatedAt = DateTime.Now,
                Translations = Translate(title, body, (lang, t, b) =>
                    new PageContentTranslation { LanguageCode = lang, Title = t, Body = b })
            });

        private async Task SeedFaqAsync()
        {
            AddFaq(1,
                new Tr("Mogu li rezervirati termin za dijete?",
                       "Can I book an appointment for my child?",
                       "Чи можу я записати дитину на прийом?"),
                new Tr("Da. Pri rezervaciji dodajte dijete kao člana obitelji i odaberite postupak za njega.",
                       "Yes. Add your child as a family member when booking and choose a procedure for them.",
                       "Так. Під час запису додайте дитину як члена родини та оберіть для неї процедуру."));

            AddFaq(2,
                new Tr("Kako otkazati termin?",
                       "How do I cancel an appointment?",
                       "Як скасувати запис?"),
                new Tr("U svom profilu, najkasnije 12 sati prije termina. Nakon toga nas nazovite.",
                       "In your profile, up to 12 hours before the appointment. After that, please call us.",
                       "У своєму профілі, не пізніше ніж за 12 годин до прийому. Пізніше – зателефонуйте нам."));

            AddFaq(3,
                new Tr("Hoću li dobiti podsjetnik?",
                       "Will I get a reminder?",
                       "Чи отримаю я нагадування?"),
                new Tr("Da, e-poštom 24 sata i 1 sat prije termina.",
                       "Yes, by email 24 hours and 1 hour before your appointment.",
                       "Так, електронною поштою за 24 години та за 1 годину до прийому."));

            await _db.SaveChangesAsync();
        }

        private void AddFaq(int sortOrder, Tr question, Tr answer) =>
            _db.FaqItems.Add(new FaqItem
            {
                SortOrder = sortOrder,
                Translations = Translate(question, answer, (lang, q, a) =>
                    new FaqItemTranslation { LanguageCode = lang, Question = q, Answer = a })
            });
    }
}
