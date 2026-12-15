using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Zemlya.Data.Models;

namespace Zemlya.Data;

public static class Seeder
{
    // Минимальный сид: только БД + роль Admin + пользователь admin@local.
    // Используется при обычном старте приложения.
    public static async Task SeedMinimalAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
        await EnsureAdminAsync(sp);
    }

    // Полный сид для CLI-режима --seed.
    public static async Task SeedFullAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();

        await SeedBlocksAsync(db);
        await SeedDistrictsAsync(db);
        await SeedObjectsAsync(db);
        await EnsureAdminAsync(sp);
    }

    private static async Task EnsureAdminAsync(IServiceProvider sp)
    {
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();

        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        var admin = await userManager.FindByEmailAsync("admin@local");
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = "admin@local",
                Email = "admin@local",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "Passw0rd!");
            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }

    private static async Task SeedBlocksAsync(AppDbContext db)
    {
        var blocks = new[]
        {
            new Block { Name = "История",      Slug = "history" },
            new Block { Name = "Архитектура",  Slug = "architecture" },
            new Block { Name = "Природа",      Slug = "nature" }
        };

        foreach (var b in blocks)
        {
            if (!await db.Blocks.AnyAsync(x => x.Name == b.Name))
            {
                db.Blocks.Add(b);
            }
        }
        await db.SaveChangesAsync();
    }

    private static async Task SeedDistrictsAsync(AppDbContext db)
    {
        var districts = new[]
        {
            new District { Name = "Центральный", Slug = "central" },
            new District { Name = "Северный",    Slug = "north" },
            new District { Name = "Южный",       Slug = "south" }
        };

        foreach (var d in districts)
        {
            if (!await db.Districts.AnyAsync(x => x.Name == d.Name))
            {
                db.Districts.Add(d);
            }
        }
        await db.SaveChangesAsync();
    }

    private static async Task SeedObjectsAsync(AppDbContext db)
    {
        var blocks = await db.Blocks.ToListAsync();
        var districts = await db.Districts.ToListAsync();

        int historyId = blocks.First(b => b.Slug == "history").Id;
        int archId = blocks.First(b => b.Slug == "architecture").Id;
        int natureId = blocks.First(b => b.Slug == "nature").Id;

        int centralId = districts.First(d => d.Slug == "central").Id;
        int northId = districts.First(d => d.Slug == "north").Id;
        int southId = districts.First(d => d.Slug == "south").Id;

        var now = DateTime.UtcNow;

        var objects = new[]
        {
            new HeritageObject
            {
                Number = 1,
                Title = "Домик Петра I",
                Slug = "domik-petra-i",
                BlockId = historyId,
                DistrictId = centralId,
                ShortText = "Первая постройка Санкт-Петербурга.",
                FullText = "Домик Петра I — старейшее гражданское здание города, построенное в 1703 году.",
                MainImagePath = "/images/domik-petra-i.jpg",
                Latitude = 59.9327,
                Longitude = 30.3075,
                Status = ObjectStatus.Published,
                PublishedAt = now
            },
            new HeritageObject
            {
                Number = 2,
                Title = "Петропавловская крепость",
                Slug = "petropavlovskaya-krepost",
                BlockId = archId,
                DistrictId = northId,
                ShortText = "Крепость, с которой начался город.",
                FullText = "Петропавловская крепость — архитектурный памятник, основанный в 1703 году.",
                MainImagePath = "/images/petropavlovskaya-krepost.jpg",
                Latitude = 59.9500,
                Longitude = 30.3167,
                Status = ObjectStatus.Published,
                PublishedAt = now
            },
            new HeritageObject
            {
                Number = 3,
                Title = "Медный всадник",
                Slug = "medny-vsadnik",
                BlockId = archId,
                DistrictId = centralId,
                ShortText = "Памятник Петру I на Сенатской площади.",
                FullText = "Медный всадник — памятник Петру Великому, установленный в 1782 году.",
                MainImagePath = "/images/medny-vsadnik.jpg",
                Latitude = 59.9364,
                Longitude = 30.3015,
                Status = ObjectStatus.Published,
                PublishedAt = now
            },
            new HeritageObject
            {
                Number = 4,
                Title = "Летний сад",
                Slug = "letniy-sad",
                BlockId = natureId,
                DistrictId = centralId,
                ShortText = "Старейший парк Санкт-Петербурга.",
                FullText = "Летний сад — старейший парк города, заложенный в 1704 году.",
                MainImagePath = "/images/letniy-sad.jpg",
                Latitude = 59.9451,
                Longitude = 30.3336,
                Status = ObjectStatus.Published,
                PublishedAt = now
            },
            new HeritageObject
            {
                Number = 5,
                Title = "Екатерининский дворец",
                Slug = "ekaterininskiy-dvorets",
                BlockId = historyId,
                DistrictId = southId,
                ShortText = "Бывшая резиденция российских императоров.",
                FullText = "Екатерининский дворец в Царском Селе — один из крупнейших дворцов Европы.",
                MainImagePath = "/images/ekaterininskiy-dvorets.jpg",
                Latitude = 59.9300,
                Longitude = 30.3400,
                Status = ObjectStatus.Published,
                PublishedAt = now
            }
        };

        foreach (var obj in objects)
        {
            if (!await db.HeritageObjects.AnyAsync(h => h.Number == obj.Number))
            {
                db.HeritageObjects.Add(obj);
            }
        }
        await db.SaveChangesAsync();
    }
}