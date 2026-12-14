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
        public static IServiceCollection AddClinicDatabase(this IServiceCollection services, string? connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException(
                    "Connection string 'ClinicDb' is missing. Set it with dotnet user-secrets (development) " +
                    "or the ConnectionStrings__ClinicDb environment variable (server).");

            services.AddDbContext<ClinicDbContext>(options =>
                options.UseNpgsql(connectionString)
                       .UseSnakeCaseNamingConvention());

            return services;
        }

        public static IServiceCollection AddClinicClock(this IServiceCollection services)
        {
            // TryAdd: only if nobody registered a TimeProvider before, so a test can register
            // a FakeTimeProvider first and this line leaves it alone.
            services.TryAddSingleton(TimeProvider.System);

            // Singleton: one clock for the whole app (it has no state that changes)
            services.AddSingleton<ClinicClock>();

            return services;
        }
    }
}
