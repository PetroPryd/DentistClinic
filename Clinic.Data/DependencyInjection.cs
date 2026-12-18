using Clinic.Data.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Data
{
    public static class DependencyInjection
    {
        // The one place that says how to talk to the database.
        // Used by the app (below) and by the tests, so both behave identically.
        public static DbContextOptionsBuilder UseClinicDatabase(this DbContextOptionsBuilder builder, string connectionString) =>
            builder.UseNpgsql(connectionString)
                   .UseSnakeCaseNamingConvention();

        public static IServiceCollection AddClinicDatabase(this IServiceCollection services, string? connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException(
                    "Connection string 'ClinicDb' is missing. Set it with dotnet user-secrets (development) " +
                    "or the ConnectionStrings__ClinicDb environment variable (server).");

            services.AddDbContext<ClinicDbContext>(options => options.UseClinicDatabase(connectionString));
            return services;
        }

        public static IServiceCollection AddClinicClock(this IServiceCollection services)
        {
            services.TryAddSingleton(TimeProvider.System);
            services.AddSingleton<ClinicClock>();
            return services;
        }
    }
}
