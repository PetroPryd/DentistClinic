using Clinic.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data
{
    // IdentityDbContext<user type, role type, key type>
    public class ClinicDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options) { }

        // Settings
        public DbSet<Language> Languages => Set<Language>();
        public DbSet<ClinicSettings> ClinicSettings => Set<ClinicSettings>();

        // Catalog
        public DbSet<ProcedureCategory> ProcedureCategories => Set<ProcedureCategory>();
        public DbSet<ProcedureCategoryTranslation> ProcedureCategoryTranslations => Set<ProcedureCategoryTranslation>();
        public DbSet<Procedure> Procedures => Set<Procedure>();
        public DbSet<ProcedureTranslation> ProcedureTranslations => Set<ProcedureTranslation>();
        public DbSet<ProcedureConflict> ProcedureConflicts => Set<ProcedureConflict>();

        // Staff
        public DbSet<Dentist> Dentists => Set<Dentist>();
        public DbSet<DentistTranslation> DentistTranslations => Set<DentistTranslation>();
        public DbSet<DentistProcedure> DentistProcedures => Set<DentistProcedure>();
        public DbSet<WorkingHours> WorkingHours => Set<WorkingHours>();
        public DbSet<TimeOff> TimeOff => Set<TimeOff>();

        protected override void ConfigureConventions(ModelConfigurationBuilder c)
        {
            c.Properties<DateTime>().HaveColumnType("timestamp without time zone");
            c.Properties<decimal>().HavePrecision(10, 2);
        }

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.Entity<ApplicationUser>().ToTable("users");
            b.Entity<IdentityRole<int>>().ToTable("roles");
            b.Entity<IdentityUserRole<int>>().ToTable("user_roles");
            b.Entity<IdentityUserClaim<int>>().ToTable("user_claims");
            b.Entity<IdentityUserLogin<int>>().ToTable("user_logins");
            b.Entity<IdentityUserToken<int>>().ToTable("user_tokens");
            b.Entity<IdentityRoleClaim<int>>().ToTable("role_claims");

            b.ApplyConfigurationsFromAssembly(typeof(ClinicDbContext).Assembly);

            foreach (var fk in b.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                var dependent = fk.DeclaringEntityType.ClrType;

                if (dependent.Namespace?.StartsWith("Microsoft.AspNetCore.Identity") == true)
                    continue;

                fk.DeleteBehavior = typeof(TranslationBase).IsAssignableFrom(dependent)
                    ? DeleteBehavior.Cascade
                    : DeleteBehavior.Restrict;
            }
        }
    }
}