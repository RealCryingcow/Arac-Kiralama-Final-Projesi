using Microsoft.AspNetCore.Identity;

namespace AracKiralamaAPI.Models
{
    public static class SeedData
    {
        public static async Task Initialize(UserManager<AppUser> userManager, RoleManager<Role> roleManager)
        {
            var roles = new Dictionary<string, string>
            {
                [RoleNames.Admin] = "Tüm sistem yetkileri",
                [RoleNames.Staff] = "Rezervasyon, mesaj ve yorum yönetimi",
                [RoleNames.Member] = "Standart üye"
            };

            foreach (var (name, description) in roles)
            {
                if (!await roleManager.RoleExistsAsync(name))
                    await roleManager.CreateAsync(new Role(name) { Description = description });
            }

            await CreateUser(userManager, "admin@arackiralama.com", "Sistem Yöneticisi", "Admin123!", RoleNames.Admin);
            await CreateUser(userManager, "personel@arackiralama.com", "Ofis Personeli", "Personel123!", RoleNames.Staff);
            await CreateUser(userManager, "uye@arackiralama.com", "Deneme Üye", "Uye123!", RoleNames.Member);
        }

        private static async Task CreateUser(UserManager<AppUser> userManager, string email, string fullName, string password, string role)
        {
            if (await userManager.FindByEmailAsync(email) != null)
                return;

            var user = new AppUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true,
                PhoneNumber = "05550000000",
                BirthDate = new DateTime(1995, 1, 1),
                LicenseDate = new DateTime(2015, 1, 1),
                DriverLicenseNo = "B-000000"
            };

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(user, role);
        }
    }
}
