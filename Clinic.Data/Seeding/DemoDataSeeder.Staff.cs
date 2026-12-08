using Clinic.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Seeding
{
    public partial class DemoDataSeeder
    {
        private async Task SeedStaffAsync()
        {
            await AddDentistAsync("ana", "ana.horvat@example.com", "Ana", "Horvat",
                color: "#4F8EF7", treatsChildren: true, sortOrder: 1,
                specialization: new Tr("Opća i dječja stomatologija",
                                       "General and paediatric dentistry",
                                       "Загальна та дитяча стоматологія"),
                bio: new Tr("Više od 10 godina iskustva, posebno s djecom i pacijentima koji se boje stomatologa.",
                            "Over 10 years of experience, especially with children and anxious patients.",
                            "Понад 10 років досвіду, особливо з дітьми та пацієнтами, які бояться стоматолога."),
                procedures: ["checkup", "cleaning", "sealing", "filling", "whitening"]);

            await AddDentistAsync("ivan", "ivan.babic@example.com", "Ivan", "Babić",
                color: "#F2A65A", treatsChildren: false, sortOrder: 2,
                specialization: new Tr("Endodoncija i oralna kirurgija",
                                       "Endodontics and oral surgery",
                                       "Ендодонтія та хірургічна стоматологія"),
                bio: new Tr("Specijaliziran za liječenje korijenskih kanala i vađenje umnjaka.",
                            "Specialised in root canal treatment and wisdom tooth extraction.",
                            "Спеціалізується на лікуванні кореневих каналів і видаленні зубів мудрості."),
                procedures: ["checkup", "filling", "rootcanal", "extraction", "whitening"]);

            await AddDentistAsync("petra", "petra.novak@example.com", "Petra", "Novak",
                color: "#7BC47F", treatsChildren: true, sortOrder: 3,
                specialization: new Tr("Ortodoncija", "Orthodontics", "Ортодонтія"),
                bio: new Tr("Planira ortodontsku terapiju za djecu i odrasle.",
                            "Plans orthodontic treatment for children and adults.",
                            "Планує ортодонтичне лікування для дітей і дорослих."),
                procedures: ["checkup", "cleaning", "orthoconsult"]);

            var ana = _dentists["ana"];
            var ivan = _dentists["ivan"];
            var petra = _dentists["petra"];

            // Ana mornings, Ivan afternoons, Monday to Friday
            for (var day = DayOfWeek.Monday; day <= DayOfWeek.Friday; day++)
            {
                AddHours(ana, day, 8, 14);
                AddHours(ivan, day, 13, 19);
            }

            // Petra: Mon, Wed, Fri with a lunch break = two rows per day
            foreach (var day in new[] { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday })
            {
                AddHours(petra, day, 8, 12);
                AddHours(petra, day, 13, 17);
            }

            // Ivan is at a conference one day, after the upcoming demo appointments
            var conferenceDay = Workday(8);
            _db.TimeOff.Add(new TimeOff
            {
                Dentist = ivan,
                StartsAt = At(conferenceDay, 0),
                EndsAt = At(conferenceDay.AddDays(1), 0),
                Reason = "Kongres"
            });

            await _db.SaveChangesAsync();
        }

        private async Task AddDentistAsync(string key, string email, string firstName, string lastName,
            string color, bool treatsChildren, int sortOrder, Tr specialization, Tr bio, string[] procedures)
        {
            var user = await CreateUserAsync(email, firstName, lastName, Roles.Dentist);

            var dentist = new Dentist
            {
                User = user,
                Title = "dr. med. dent.",
                CalendarColor = color,
                TreatsChildren = treatsChildren,
                SortOrder = sortOrder,
                Translations = Translate(specialization, bio, (lang, s, b) =>
                    new DentistTranslation { LanguageCode = lang, Specialization = s, Bio = b }),
                DentistProcedures = procedures
                    .Select(k => new DentistProcedure { Procedure = _procedures[k] })
                    .ToList()
            };

            _db.Dentists.Add(dentist);
            _dentists[key] = dentist;
            await _db.SaveChangesAsync();
        }

        private void AddHours(Dentist dentist, DayOfWeek day, int fromHour, int toHour) =>
            _db.WorkingHours.Add(new WorkingHours
            {
                Dentist = dentist,
                DayOfWeek = day,
                StartTime = new TimeOnly(fromHour, 0),
                EndTime = new TimeOnly(toHour, 0)
            });
    }
}
