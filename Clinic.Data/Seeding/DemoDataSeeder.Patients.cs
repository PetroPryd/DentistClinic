using Clinic.Data.Entities;
using Clinic.Data.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Seeding
{
    public partial class DemoDataSeeder
    {
        private async Task SeedPatientsAsync()
        {
            // Marija has an account (the demo patient login); her son Luka has none
            var marijaUser = await CreateUserAsync("marija.kovac@example.com", "Marija", "Kovač", Roles.Patient);

            var marija = AddPatient("marija", "Marija", "Kovač", new DateOnly(1988, 4, 12), "marija.kovac@example.com", "+385 91 000 0001", "hr", marijaUser);
            var luka = AddPatient("luka", "Luka", "Kovač", new DateOnly(2018, 9, 3), null, null, "hr");
            var tomislav = AddPatient("tomislav", "Tomislav", "Jurić", new DateOnly(1975, 2, 20), "tomislav.juric@example.com", "+385 98 000 0002", "hr");   // walk-in, no account
            var olena = AddPatient("olena", "Olena", "Petrenko", new DateOnly(1995, 6, 30), "olena.petrenko@example.com", "+385 95 000 0003", "uk");   // reads the site in Ukrainian

            _db.PatientRelations.Add(new PatientRelation
            {
                Guardian = marija,
                Dependent = luka,
                Relationship = Relationship.Child,
                CanBook = true,
                CanViewHistory = true,
                CreatedAt = DateTime.Now
            });

            // Save first: the consent for Luka needs Marija's id (RecordedByPatientId has no navigation)
            await _db.SaveChangesAsync();

            AddConsent(marija, ConsentType.PrivacyPolicy);
            AddConsent(marija, ConsentType.TermsOfService);
            AddConsent(luka, ConsentType.DependentDataSharing, recordedBy: marija);
            AddConsent(tomislav, ConsentType.PrivacyPolicy);
            AddConsent(olena, ConsentType.PrivacyPolicy);

            await _db.SaveChangesAsync();
        }

        private Patient AddPatient(string key, string firstName, string lastName, DateOnly dateOfBirth,
            string? email, string? phone, string language, ApplicationUser? user = null)
        {
            var patient = new Patient
            {
                User = user,
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = dateOfBirth,
                Email = email,
                NormalizedEmail = email?.Trim().ToLowerInvariant(),
                Phone = phone,
                PreferredLanguageCode = language,
                CreatedAt = DateTime.Now
            };

            _db.Patients.Add(patient);
            _patients[key] = patient;
            return patient;
        }

        private void AddConsent(Patient patient, ConsentType type, Patient? recordedBy = null) =>
            _db.ConsentRecords.Add(new ConsentRecord
            {
                Patient = patient,
                Type = type,
                PolicyVersion = "2026-11",
                Granted = true,
                RecordedAt = DateTime.Now,
                RecordedByPatientId = recordedBy?.Id
            });
    }
}
