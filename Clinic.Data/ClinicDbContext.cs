using Clinic.Data.Entities;
using Clinic.Data.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data
{
    public class ClinicDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options) { }

        // Settings and content
        public DbSet<Language> Languages => Set<Language>();
        public DbSet<ClinicSettings> ClinicSettings => Set<ClinicSettings>();
        public DbSet<ClinicOpeningHours> ClinicOpeningHours => Set<ClinicOpeningHours>();
        public DbSet<ClinicClosure> ClinicClosures => Set<ClinicClosure>();
        public DbSet<PageContent> PageContents => Set<PageContent>();
        public DbSet<PageContentTranslation> PageContentTranslations => Set<PageContentTranslation>();
        public DbSet<FaqItem> FaqItems => Set<FaqItem>();
        public DbSet<FaqItemTranslation> FaqItemTranslations => Set<FaqItemTranslation>();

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

        // Patients
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<PatientRelation> PatientRelations => Set<PatientRelation>();
        public DbSet<ConsentRecord> ConsentRecords => Set<ConsentRecord>();

        // Booking and clinical
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<AppointmentProcedure> AppointmentProcedures => Set<AppointmentProcedure>();
        public DbSet<TreatmentRecord> TreatmentRecords => Set<TreatmentRecord>();
        public DbSet<TreatmentItem> TreatmentItems => Set<TreatmentItem>();

        // Notifications, waitlist, audit
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<WaitlistEntry> WaitlistEntries => Set<WaitlistEntry>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void ConfigureConventions(ModelConfigurationBuilder c)
        {
            c.Properties<DateTime>().HaveColumnType("timestamp without time zone");
            c.Properties<decimal>().HavePrecision(10, 2);

            // Enums stored by name
            c.Properties<Relationship>().HaveConversion<string>().HaveMaxLength(30);
            c.Properties<ConsentType>().HaveConversion<string>().HaveMaxLength(30);
            c.Properties<BookingMode>().HaveConversion<string>().HaveMaxLength(30);
            c.Properties<BookingStatus>().HaveConversion<string>().HaveMaxLength(30);
            c.Properties<BookingSource>().HaveConversion<string>().HaveMaxLength(30);
            c.Properties<AppointmentStatus>().HaveConversion<string>().HaveMaxLength(30);
            c.Properties<NotificationType>().HaveConversion<string>().HaveMaxLength(30);
            c.Properties<NotificationChannel>().HaveConversion<string>().HaveMaxLength(30);
            c.Properties<NotificationStatus>().HaveConversion<string>().HaveMaxLength(30);
            c.Properties<WaitlistStatus>().HaveConversion<string>().HaveMaxLength(30);
            c.Properties<AuditAction>().HaveConversion<string>().HaveMaxLength(30);
        }

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.HasPostgresExtension("btree_gist");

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