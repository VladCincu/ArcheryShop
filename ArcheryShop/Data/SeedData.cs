using ArcheryShop.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ArcheryShop.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Creeaza baza de date SQLite direct din modele (fara a necesita migrari EF pre-generate).
            // Daca preferi sa folosesti migrari EF Core, vezi instructiunile din README.md.
            await context.Database.EnsureCreatedAsync();

            await SeedRolesAndAdminAsync(scope.ServiceProvider);
            await SeedCatalogAsync(context);
        }

        private static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "Admin", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            const string adminEmail = "admin@arcus-shop.ro";
            const string adminPassword = "Admin123!";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }

        private static async Task SeedCatalogAsync(ApplicationDbContext context)
        {
            if (await context.Categories.AnyAsync())
            {
                return; // catalogul a fost deja populat
            }

            var arcuri = new Category { Name = "Arcuri", Slug = "arcuri", Description = "Arcuri recurve, compound si traditionale pentru toate nivelurile." };
            var sageti = new Category { Name = "Sageti", Slug = "sageti", Description = "Sageti din carbon, aluminiu si lemn, pentru antrenament si competitie." };
            var tolbe = new Category { Name = "Tolbe", Slug = "tolbe", Description = "Tolbe de sold, de spate si de camp pentru transportul sagetilor." };
            var accesorii = new Category { Name = "Accesorii", Slug = "accesorii", Description = "Lansatoare, viziere, stabilizatoare si alte accesorii de tir cu arcul." };
            var protectie = new Category { Name = "Echipament de protectie", Slug = "echipament-protectie", Description = "Aparatori de brat, degetare si echipament de protectie." };
            var tinte = new Category { Name = "Tinte", Slug = "tinte", Description = "Tinte de burete, paie si fete de tinta pentru antrenament." };

            context.Categories.AddRange(arcuri, sageti, tolbe, accesorii, protectie, tinte);
            await context.SaveChangesAsync();

            var products = new List<Product>
            {
                new Product
                {
                    Name = "Arc Recurve Traditional 62\"",
                    Description = "Arc recurve din lemn laminat, ideal pentru incepatori si tir instinctiv. Greutate de tragere 30 lbs.",
                    Price = 899.00m, Stock = 12, Brand = "Samick", Sku = "ARC-REC-62-30",
                    ImageUrl = "https://images.unsplash.com/photo-1602524207977-49f8c68a1c6a?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = true, CategoryId = arcuri.Id
                },
                new Product
                {
                    Name = "Arc Compound Sirius X",
                    Description = "Arc compound pentru competitie, reglaj 40-60 lbs, let-off 80%, ideal pentru vanatoare si 3D.",
                    Price = 2450.00m, Stock = 8, Brand = "Bear Archery", Sku = "ARC-CMP-SIRIUS",
                    ImageUrl = "https://images.unsplash.com/photo-1610046301674-fc4a80e0d321?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = true, CategoryId = arcuri.Id
                },
                new Product
                {
                    Name = "Arc Recurve Olimpic ILF",
                    Description = "Mâner ILF din aluminiu CNC cu brate din carbon, folosit in competitii olimpice.",
                    Price = 1890.00m, Stock = 5, Brand = "Win&Win", Sku = "ARC-REC-ILF-OLY",
                    ImageUrl = "https://images.unsplash.com/photo-1591491634026-2b0dae1e9d3d?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = false, CategoryId = arcuri.Id
                },
                new Product
                {
                    Name = "Set 12 Sageti Carbon Spine 500",
                    Description = "Sageti din fibra de carbon, lungime 30\", varfuri incluse, pene din plastic 2 inch.",
                    Price = 340.00m, Stock = 40, Brand = "Easton", Sku = "SAG-CRB-500-12",
                    ImageUrl = "https://images.unsplash.com/photo-1602524207977-49f8c68a1c6a?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = true, CategoryId = sageti.Id
                },
                new Product
                {
                    Name = "Sageti Aluminiu pentru Incepatori (set 6)",
                    Description = "Sageti robuste din aluminiu, potrivite pentru antrenament intensiv la incepatori.",
                    Price = 165.00m, Stock = 60, Brand = "Cartel", Sku = "SAG-ALU-6",
                    ImageUrl = "https://images.unsplash.com/photo-1602524207977-49f8c68a1c6a?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = false, CategoryId = sageti.Id
                },
                new Product
                {
                    Name = "Sageti Traditionale din Lemn Cedru",
                    Description = "Sageti din lemn de cedru, pene naturale, pentru tir instinctiv si traditional.",
                    Price = 220.00m, Stock = 25, Brand = "Bearpaw", Sku = "SAG-LEMN-CEDRU",
                    ImageUrl = "https://images.unsplash.com/photo-1602524207977-49f8c68a1c6a?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = false, CategoryId = sageti.Id
                },
                new Product
                {
                    Name = "Tolba de Sold cu 3 Compartimente",
                    Description = "Tolba ajustabila pentru sold, confectionata din piele ecologica, 3 compartimente pentru sageti.",
                    Price = 210.00m, Stock = 20, Brand = "Bearpaw", Sku = "TLB-SOLD-3C",
                    ImageUrl = "https://images.unsplash.com/photo-1595079676339-1534801ad6cf?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = true, CategoryId = tolbe.Id
                },
                new Product
                {
                    Name = "Tolba de Spate din Piele",
                    Description = "Tolba traditionala de spate, din piele naturala, capacitate 24 de sageti.",
                    Price = 380.00m, Stock = 10, Brand = "Bearpaw", Sku = "TLB-SPATE-PIELE",
                    ImageUrl = "https://images.unsplash.com/photo-1595079676339-1534801ad6cf?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = false, CategoryId = tolbe.Id
                },
                new Product
                {
                    Name = "Tolba de Camp pentru Competitie",
                    Description = "Tolba usoara pentru tir de camp, cu buzunare pentru accesorii si suport pentru arc.",
                    Price = 295.00m, Stock = 15, Brand = "Easton", Sku = "TLB-CAMP-COMP",
                    ImageUrl = "https://images.unsplash.com/photo-1595079676339-1534801ad6cf?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = false, CategoryId = tolbe.Id
                },
                new Product
                {
                    Name = "Viziera Optica cu Lupa 4x",
                    Description = "Viziera de precizie cu lupa 4x, ajustabila, pentru arcuri recurve si compound.",
                    Price = 175.00m, Stock = 18, Brand = "Shibuya", Sku = "ACC-VIZ-4X",
                    ImageUrl = "https://images.unsplash.com/photo-1602524207977-49f8c68a1c6a?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = true, CategoryId = accesorii.Id
                },
                new Product
                {
                    Name = "Stabilizator Carbon 30\"",
                    Description = "Stabilizator din fibra de carbon, reduce vibratiile si imbunatateste echilibrul arcului.",
                    Price = 260.00m, Stock = 22, Brand = "Win&Win", Sku = "ACC-STAB-30",
                    ImageUrl = "https://images.unsplash.com/photo-1602524207977-49f8c68a1c6a?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = false, CategoryId = accesorii.Id
                },
                new Product
                {
                    Name = "Lansator de Sageti (Release Aid)",
                    Description = "Lansator ergonomic cu declansare pe degetul mare, pentru arcuri compound.",
                    Price = 195.00m, Stock = 30, Brand = "Scott Archery", Sku = "ACC-LANS-01",
                    ImageUrl = "https://images.unsplash.com/photo-1602524207977-49f8c68a1c6a?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = false, CategoryId = accesorii.Id
                },
                new Product
                {
                    Name = "Aparatoare de Brat din Piele",
                    Description = "Aparatoare reglabila din piele, protejeaza antebratul de coarda arcului.",
                    Price = 65.00m, Stock = 50, Brand = "Bearpaw", Sku = "PRT-APB-PIELE",
                    ImageUrl = "https://images.unsplash.com/photo-1595079676339-1534801ad6cf?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = false, CategoryId = protectie.Id
                },
                new Product
                {
                    Name = "Degetar din Piele 3 Degete",
                    Description = "Degetar traditional pentru protectia degetelor la tragerea cu arcul recurve.",
                    Price = 55.00m, Stock = 45, Brand = "Cartel", Sku = "PRT-DEG-3D",
                    ImageUrl = "https://images.unsplash.com/photo-1595079676339-1534801ad6cf?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = true, CategoryId = protectie.Id
                },
                new Product
                {
                    Name = "Tinta din Burete 60x60 cm",
                    Description = "Tinta din burete auto-cicatrizant, potrivita pentru arcuri recurve si compound, grosime 15 cm.",
                    Price = 320.00m, Stock = 14, Brand = "Delta McKenzie", Sku = "TNT-BUR-60",
                    ImageUrl = "https://images.unsplash.com/photo-1602524207977-49f8c68a1c6a?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = true, CategoryId = tinte.Id
                },
                new Product
                {
                    Name = "Fete de Tinta Set 10 buc (40cm)",
                    Description = "Set 10 fete de tinta din hartie, diametru 40 cm, cercuri de punctaj standard WA.",
                    Price = 45.00m, Stock = 70, Brand = "Cartel", Sku = "TNT-FETE-40",
                    ImageUrl = "https://images.unsplash.com/photo-1602524207977-49f8c68a1c6a?auto=format&fit=crop&w=600&q=80",
                    IsFeatured = false, CategoryId = tinte.Id
                }
            };

            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }
    }
}
