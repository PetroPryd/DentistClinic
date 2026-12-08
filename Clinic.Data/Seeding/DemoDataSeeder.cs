using Clinic.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data.Seeding
{
    // Fills the database with an invented clinic for the demo site.
    // partial: this class is split over the DemoDataSeeder.*.cs files, one per area.
    public partial class DemoDataSeeder
    {
        private readonly ClinicDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SeedOptions _options;
        private readonly ILogger<DemoDataSeeder> _logger;

        // Filled as we go: later parts need earlier ones (appointments need procedures, dentists, patients)
        private readonly Dictionary<string, Procedure> _procedures = new();
        private readonly Dictionary<string, Dentist> _dentists = new();
        private readonly Dictionary<string, Patient> _patients = new();
        private readonly HashSet<DateOnly> _closedDays = new();
        private DateOnly _today;

        public DemoDataSeeder(
            ClinicDbContext db,
            UserManager<ApplicationUser> userManager,
            IOptions<SeedOptions> options,
            ILogger<DemoDataSeeder> logger)
        {
            _db = db;
            _userManager = userManager;
            _options = options.Value;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            // The demo data is seeded as one unit, so one check is enough
            if (await _db.Dentists.AnyAsync())
            {
                _logger.LogInformation("Demo data already present - skipping");
                return;
            }

            _today = DateOnly.FromDateTime(DateTime.Now);   // replaced by the clinic clock in step 11

            // One transaction around everything: if any part fails, NOTHING is saved,
            // and the next start tries again on a clean database instead of half a demo.
            // UserManager works through the same DbContext, so the demo users are inside it too.
            await using var transaction = await _db.Database.BeginTransactionAsync();

            await SeedClinicCalendarAsync();
            await SeedPageContentAsync();
            await SeedFaqAsync();
            await SeedCatalogAsync();
            await SeedStaffAsync();
            await SeedPatientsAsync();
            await SeedAppointmentsAsync();

            await transaction.CommitAsync();
            _logger.LogInformation("Seeded demo data");
        }

        // ---------- helpers used by the other files ----------

        // One text in the three languages, always in the order hr, en, uk
        private sealed record Tr(string Hr, string En, string Uk);

        // Turns one or two Tr texts into one translation row per language
        private static List<T> Translate<T>(Tr text, Func<string, string, T> make) =>
            [make("hr", text.Hr), make("en", text.En), make("uk", text.Uk)];

        private static List<T> Translate<T>(Tr first, Tr second, Func<string, string, string, T> make) =>
            [make("hr", first.Hr, second.Hr), make("en", first.En, second.En), make("uk", first.Uk, second.Uk)];

        // Creates a login with a role through UserManager (hashed password)
        private async Task<ApplicationUser> CreateUserAsync(string email, string firstName, string lastName,
            string role, string language = "hr")
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName,
                PreferredLanguageCode = language,
                CreatedAt = DateTime.Now
            };

            // Without a demo password the account exists but can't log in (until a password reset)
            var result = string.IsNullOrWhiteSpace(_options.DemoPassword)
                ? await _userManager.CreateAsync(user)
                : await _userManager.CreateAsync(user, _options.DemoPassword);

            DatabaseSeeder.EnsureSucceeded(result, $"create demo user {email}");
            DatabaseSeeder.EnsureSucceeded(await _userManager.AddToRoleAsync(user, role), $"give {email} the {role} role");
            return user;
        }

        // Counts working days from today: +1 = next working day, -1 = previous one.
        // Skips weekends and clinic closures, so demo appointments never land on a closed day.
        private DateOnly Workday(int count)
        {
            var day = _today;
            var step = count > 0 ? 1 : -1;
            var remaining = Math.Abs(count);

            while (remaining > 0)
            {
                day = day.AddDays(step);
                if (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || _closedDays.Contains(day))
                    continue;
                remaining--;
            }
            return day;
        }

        // A date plus a time of day -> DateTime (Kind = Unspecified, what timestamp without time zone expects)
        private static DateTime At(DateOnly day, int hour, int minute = 0) =>
            day.ToDateTime(new TimeOnly(hour, minute));
    }
}
