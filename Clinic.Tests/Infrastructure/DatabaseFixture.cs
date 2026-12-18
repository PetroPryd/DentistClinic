using Clinic.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Testcontainers.PostgreSql;

namespace Clinic.Tests.Infrastructure
{
    // Starts ONE PostgreSQL container for all database tests, applies every migration,
    // and removes the container at the end. Starting it takes a few seconds, so it's
    // shared instead of started per test.
    public class DatabaseFixture : IAsyncLifetime
    {
        private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:18").Build();

        // A fresh DbContext pointing at the test container, configured like the app
        public ClinicDbContext CreateContext()
        {
            var builder = new DbContextOptionsBuilder<ClinicDbContext>();
            builder.UseClinicDatabase(_container.GetConnectionString());   // configures the builder
            return new ClinicDbContext(builder.Options);                   // Options from the GENERIC builder
        }

        public async Task InitializeAsync()        // v3: public async ValueTask InitializeAsync()
        {
            await _container.StartAsync();

            // The same migrations as the real database, hand-written SQL included
            await using var db = CreateContext();
            await db.Database.MigrateAsync();
        }

        public async Task DisposeAsync()           // v3: public async ValueTask DisposeAsync()
        {
            await _container.DisposeAsync();
        }
    }

    // Every test class marked [Collection("Database")] shares the one fixture above.
    // xUnit also runs the tests of one collection one at a time, never in parallel.
    [CollectionDefinition("Database")]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
    {
    }
}
