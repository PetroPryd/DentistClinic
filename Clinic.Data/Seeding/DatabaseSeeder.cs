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
    // Applies migrations and fills an empty database. Safe to run on every startup:
    // every step checks first and only adds what's missing.
    public class DatabaseSeeder
    {
        private readonly ClinicDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly DemoDataSeeder _demoDataSeeder;
        private readonly SeedOptions _options;
        private readonly ILogger<DatabaseSeeder> _logger;

        public DatabaseSeeder(
            ClinicDbContext db,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<int>> roleManager,
            DemoDataSeeder demoDataSeeder,
            IOptions<SeedOptions> options,
            ILogger<DatabaseSeeder> logger)
        {
            _db = db;
            _userManager = userManager;
            _roleManager = roleManager;
            _demoDataSeeder = demoDataSeeder;
            _options = options.Value;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            await _db.Database.MigrateAsync();

            await SeedLanguagesAsync();
            await SeedSettingsAsync();
            await SeedRolesAsync();
            await SeedAdminAsync();

            // Only on the demo site, never for a real clinic
            if (_options.DemoData)
                await _demoDataSeeder.SeedAsync();
        }

        private async Task SeedLanguagesAsync()
        {
            if (await _db.Languages.AnyAsync()) return;

            _db.Languages.AddRange(
                new Language { Code = "hr", Name = "Croatian", NativeName = "Hrvatski", IsDefault = true, SortOrder = 1 },
                new Language { Code = "en", Name = "English", NativeName = "English", SortOrder = 2 },
                new Language { Code = "uk", Name = "Ukrainian", NativeName = "Українська", SortOrder = 3 });

            await _db.SaveChangesAsync();
            _logger.LogInformation("Seeded 3 languages");
        }

        private async Task SeedSettingsAsync()
        {
            if (await _db.ClinicSettings.AnyAsync()) return;

            _db.ClinicSettings.Add(new ClinicSettings
            {
                Name = "Dental Studio Demo",
                Address = "Ulica Primjera 1",
                City = "Zagreb",
                PostalCode = "10000",
                Phone = "+385 1 000 0000",
                Email = "info@example.com",
                IsDemo = _options.DemoData
            });

            await _db.SaveChangesAsync();
            _logger.LogInformation("Seeded clinic settings");
        }

        private async Task SeedRolesAsync()
        {
            foreach (var role in new[] { Roles.Admin, Roles.Dentist, Roles.Patient })
            {
                if (await _roleManager.RoleExistsAsync(role)) continue;

                EnsureSucceeded(await _roleManager.CreateAsync(new IdentityRole<int>(role)), $"create role '{role}'");
                _logger.LogInformation("Created role {Role}", role);
            }
        }

        private async Task SeedAdminAsync()
        {
            if (string.IsNullOrWhiteSpace(_options.AdminEmail) || string.IsNullOrWhiteSpace(_options.AdminPassword))
            {
                _logger.LogWarning("Seed:AdminEmail / Seed:AdminPassword are not set - no admin account created");
                return;
            }

            if (await _userManager.FindByEmailAsync(_options.AdminEmail) is not null) return;

            var admin = new ApplicationUser
            {
                UserName = _options.AdminEmail,
                Email = _options.AdminEmail,
                EmailConfirmed = true,
                FirstName = "Clinic",
                LastName = "Admin",
                CreatedAt = DateTime.Now
            };

            EnsureSucceeded(await _userManager.CreateAsync(admin, _options.AdminPassword), "create the admin user");
            EnsureSucceeded(await _userManager.AddToRoleAsync(admin, Roles.Admin), "give the admin user the Admin role");

            _logger.LogInformation("Created admin account {Email}", _options.AdminEmail);
        }

        // internal (not private): DemoDataSeeder uses it too. internal = visible inside Clinic.Data only.
        internal static void EnsureSucceeded(IdentityResult result, string action)
        {
            if (result.Succeeded) return;

            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Seeding failed to {action}: {errors}");
        }
    }
}
