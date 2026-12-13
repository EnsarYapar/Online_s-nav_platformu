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

            string[] roles = { "Admin", "Uye" };
            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new AppRole { Name = roleName });
                }
            }

            string[] legacyUserNames = { "admin", "uye", "ayse", "mehmet", "zeynep" };
            foreach (var legacyName in legacyUserNames)
            {
                var legacyUser = await userManager.FindByNameAsync(legacyName);
                if (legacyUser != null)
                {
                    var oldAssignments = await db.ExamAssignments
                        .Where(a => a.UserId == legacyUser.Id)
                        .ToListAsync();
                    if (oldAssignments.Count > 0)
                    {
                        db.ExamAssignments.RemoveRange(oldAssignments);
                    }

                    var oldSessions = await db.ExamSessions
                        .Where(s => s.StudentUserName == legacyName)
                        .ToListAsync();
                    if (oldSessions.Count > 0)
                    {
                        db.ExamSessions.RemoveRange(oldSessions);
                    }

                    await db.SaveChangesAsync();
                    await userManager.DeleteAsync(legacyUser);
                }
            }

            var seedUsers = new (string UserName, string Password, string FullName, string Email, string Role)[]
            {
                ("yonetici", "Yonetici123!", "Caner Yıldız", "yonetici@sinavportal.com", "Admin"),
                ("ogrenci1", "Ogrenci1!", "Can Aydın", "can@sinavportal.com", "Uye"),
                ("ogrenci2", "Ogrenci2!", "Elif Karahan", "elif@sinavportal.com", "Uye"),
                ("ogrenci3", "Ogrenci3!", "Burak Özkan", "burak@sinavportal.com", "Uye")
            };

            var userIds = new Dictionary<string, string>();
            foreach (var u in seedUsers)
            {
                var existing = await userManager.FindByNameAsync(u.UserName);
                if (existing == null)
                {
                    existing = new AppUser
                    {
                        UserName = u.UserName,
                        FullName = u.FullName,
                        Email = u.Email,
                        PhotoUrl = "no-img.png",
                        EmailConfirmed = true
                    };
                    var result = await userManager.CreateAsync(existing, u.Password);
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(existing, u.Role);
                    }
                }
                else if (!await userManager.IsInRoleAsync(existing, u.Role))
                {
                    await userManager.AddToRoleAsync(existing, u.Role);
                }

                userIds[u.UserName] = existing.Id;
            }

            var existingExamIds = await db.Exams.Select(e => e.Id).ToListAsync();
            var plan = new (string UserName, int ExamId)[]
            {
                ("ogrenci1", 1),
                ("ogrenci2", 2),
                ("ogrenci3", 3)
            };

            var now = DateTime.Now;
            foreach (var entry in plan)
            {
                if (!userIds.ContainsKey(entry.UserName) || !existingExamIds.Contains(entry.ExamId))
                {
                    continue;
                }

                var uid = userIds[entry.UserName];
                var exists = await db.ExamAssignments.AnyAsync(a => a.ExamId == entry.ExamId && a.UserId == uid);
                if (!exists)
                {
                    db.ExamAssignments.Add(new ExamAssignment
                    {
                        ExamId = entry.ExamId,
                        UserId = uid,
                        IsActive = true,
                        Created = now,
                        Updated = now
                    });
                }
            }
            await db.SaveChangesAsync();
        }
    }
}
