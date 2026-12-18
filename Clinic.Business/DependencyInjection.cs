using Clinic.Business.Catalog;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Business
{
    public static class DependencyInjection
    {
        // Every business service, registered in one place for all three hosts
        public static IServiceCollection AddClinicBusiness(this IServiceCollection services)
        {
            // Scoped = one instance per web request, like the DbContext it uses
            services.AddScoped<CatalogService>();
            return services;
        }
    }
}
