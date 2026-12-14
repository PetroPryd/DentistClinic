using Clinic.Data;
using Clinic.Data.Entities;
using Clinic.Data.Seeding;
using Clinic.Data.Time;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddClinicDatabase(builder.Configuration.GetConnectionString("ClinicDb"));
builder.Services.Configure<ClinicOptions>(builder.Configuration.GetSection(ClinicOptions.SectionName));
builder.Services.AddClinicClock();

// Identity: users, roles, password hashing, sign-in cookie.
// Password rules, lockout and the login pages come in step 17.
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole<int>>(options =>
    {
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ClinicDbContext>()   // store users and roles in our DbContext
    .AddDefaultTokenProviders();                   // tokens for password reset / email confirmation

// Seeding: options from the "Seed" section, the seeder itself per scope
builder.Services.Configure<SeedOptions>(builder.Configuration.GetSection(SeedOptions.SectionName));
builder.Services.AddScoped<DatabaseSeeder>();
builder.Services.Configure<SeedOptions>(builder.Configuration.GetSection(SeedOptions.SectionName));
builder.Services.AddScoped<DemoDataSeeder>();
builder.Services.AddScoped<DatabaseSeeder>();

var app = builder.Build();

// Migrate and seed before the first request.
// The DbContext is "scoped" (one per request), and at startup there is no request,
// so we create a scope by hand and dispose of it when we're done.
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();