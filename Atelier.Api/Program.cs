using Atelier.Api.Data.Context;
using Atelier.Api.Startup;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder.Configuration, builder.Environment);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await app.ApplyMigrationsAsync();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AtelierDbContext>();

    var placeholderAdmins = await db.Admins
        .Where(a => a.PasswordHash == "PLACEHOLDER_HASH_REPLACE_WITH_BCRYPT")
        .ToListAsync();

    if (placeholderAdmins.Count > 0)
    {
        var defaultHash = BCrypt.Net.BCrypt.HashPassword("Admin123!");
        foreach (var admin in placeholderAdmins)
            admin.PasswordHash = defaultHash;

        await db.SaveChangesAsync();
    }
    else if (!await db.Admins.AnyAsync())
    {
        db.Admins.Add(new Atelier.Api.Data.Entities.Admin
        {
            Email = "admin@atelier-uyuta.ru",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            FullName = "Алексей Смирнов",
            Role = "superadmin",
            IsActive = true
        });
        await db.SaveChangesAsync();
    }
}

app.UseApplicationPipeline();

app.Run();