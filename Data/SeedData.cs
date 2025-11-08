using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CeramicOrder.Data
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()
                );
            if (context == null || context.Cities == null)
            {
                throw new NullReferenceException("");
            }
            if (context.Cities.Any())
            {
                return;
            }
            context.Cities.AddRange(
                new City
                {
                    CityName = "Чебоксары"
                },
                new City
                {
                    CityName = "Москва"
                },
                new City
                {
                    CityName = "Санкт-Петербург"
                }
                );
            context.SaveChanges();
            var user1 = new ApplicationUser
            {
                UserName = "strangcheb@mail.ru",
                Email = "strangcheb@mail.ru",
                Surname = "Иванова",
                Name = "Елена",
                SecSurname = "Александровна",
                CityId = 1,
                NormalizedEmail = "STRANGCHEB@MAIL.RU",
                NormalizedUserName = "STRANGCHEB@MAIL.RU",
                LockoutEnabled = true
            };

            var user2 = new ApplicationUser
            {
                UserName = "strangcheb@gmail.com",
                Email = "strangcheb@gmail.com",
                Surname = "Петров",
                Name = "Петр",
                SecSurname = "Петрович",
                CityId = 1,
                NormalizedEmail = "STRANGCHEB@GMAIL.COM",
                NormalizedUserName = "STRANGCHEB@GMAIL.COM",
                LockoutEnabled = true
            };

            var passwordHash = new PasswordHasher<ApplicationUser>();
            user1.PasswordHash = passwordHash.HashPassword(user1, "Password123!");
            user2.PasswordHash = passwordHash.HashPassword(user1, "Password123!");

            var role1 = new IdentityRole("Administrator");
            var role2 = new IdentityRole("User");

            context.Roles.Add(role1);
            context.Roles.Add(role2);
            context.Users.Add(user1);
            context.Users.Add(user2);
            context.SaveChanges();

            context.UserRoles.Add(
                new IdentityUserRole<string>
                {
                    RoleId = role1.Id,
                    UserId = user1.Id,
                }
                );

            context.UserRoles.Add(
                new IdentityUserRole<string>
                {
                    RoleId = role2.Id,
                    UserId = user2.Id,
                }
                );

            context.SaveChanges();
        }
    }
}
