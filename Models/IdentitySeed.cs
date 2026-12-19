using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Online_sınav_platformu.Models
{
    public static class IdentitySeed
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new AppRole { Name = "Admin" });
            }
            if (!await roleManager.RoleExistsAsync("Uye"))
            {
                await roleManager.CreateAsync(new AppRole { Name = "Uye" });
            }

            await CreateUserAsync(userManager, "yonetici", "Yonetici123!", "Caner Yıldız", "yonetici@sinavportal.com", "Admin");
            var ogrenci1 = await CreateUserAsync(userManager, "ogrenci1", "Ogrenci1!", "Can Aydın", "can@sinavportal.com", "Uye");
            var ogrenci2 = await CreateUserAsync(userManager, "ogrenci2", "Ogrenci2!", "Elif Karahan", "elif@sinavportal.com", "Uye");
            var ogrenci3 = await CreateUserAsync(userManager, "ogrenci3", "Ogrenci3!", "Burak Özkan", "burak@sinavportal.com", "Uye");

            await AssignExamAsync(db, ogrenci1.Id, 1);
            await AssignExamAsync(db, ogrenci2.Id, 2);
            await AssignExamAsync(db, ogrenci3.Id, 3);
            await db.SaveChangesAsync();
        }

        private static async Task<AppUser> CreateUserAsync(UserManager<AppUser> userManager, string userName, string password, string fullName, string email, string role)
        {
            var user = await userManager.FindByNameAsync(userName);
            if (user == null)
            {
                user = new AppUser
                {
                    UserName = userName,
                    FullName = fullName,
                    Email = email,
                    PhotoUrl = "no-img.png",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
            else if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }

            return user;
        }

        private static async Task AssignExamAsync(AppDbContext db, string userId, int examId)
        {
            if (!await db.Exams.AnyAsync(e => e.Id == examId))
            {
                return;
            }
            if (!await db.ExamAssignments.AnyAsync(a => a.ExamId == examId && a.UserId == userId))
            {
                db.ExamAssignments.Add(new ExamAssignment
                {
                    ExamId = examId,
                    UserId = userId,
                    IsActive = true,
                    Created = DateTime.Now,
                    Updated = DateTime.Now
                });
            }
        }
    }
}
