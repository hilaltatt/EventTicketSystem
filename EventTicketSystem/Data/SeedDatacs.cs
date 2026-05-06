using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EventTicketSystem.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // 1. ROL TANIMLAMALARI
            // Sistemdeki rütbeleri (Admin ve User) oluşturuyoruz.
            string[] roleNames = { "Admin", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. YENİ ADMİN OLUŞTURMA (ECE)
            // Hilal yerine artık Ece'yi admin olarak atıyoruz.
            var adminEmail = "ece@gmail.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                // Yeni Admin Şifresi: Ece.24107
                var result = await userManager.CreateAsync(adminUser, "Ece.24107");

                if (result.Succeeded)
                {
                    // Kullanıcı başarıyla oluşturulduysa ona "Admin" yetkisi veriyoruz.
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}