using Microsoft.EntityFrameworkCore;
using MuseumApp.Data;

var builder = WebApplication.CreateBuilder(args);

// PostgreSQL через EF Core
builder.Services.AddDbContext<MuseumDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// MVC (контролери + представлення) та API-контролери
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Створення БД (якщо її немає) і початкові дані.
// Для міграцій замініть EnsureCreatedAsync на MigrateAsync (див. README).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MuseumDbContext>();
    await db.Database.EnsureCreatedAsync();
    await DbSeeder.SeedAsync(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();   // wwwroot: css, js, lib

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
