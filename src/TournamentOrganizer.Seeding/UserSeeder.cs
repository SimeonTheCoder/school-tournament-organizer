using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TournamentOrganizer.Infrastructure;
using TournamentOrganizer.Infrastructure.Data;
using TournamentOrganizer.Infrastructure.Data.Models;
using TournamentOrganizer.Seeding.Models;

namespace TournamentOrganizer.Seeding;

public class UserSeeder
{
    readonly static Random random = new();

    const string UsersJsonPath = "../TournamentOrganizer.Seeding/Data/users.json";

    const string SpecialSymbols = "_;*^%#@!()";

    static char RandomCapitalLetter() => (char) (random.Next() % 26 + 'A');
    static char RandomLowercaseLetter() => (char) (random.Next() % 26 + 'a');
    static char RandomDigit() => (char) (random.Next() % 10 + '0');
    static char RandomSpecial() => SpecialSymbols[random.Next() % SpecialSymbols.Length];

    static string GeneratePassword(int length)
    {
        StringBuilder builder = new();

        int digitPos = random.Next() % length;
        int randomCapitalLetterPos = random.Next() % length;
        int randomNonAlphanumberic = random.Next() % length;

        while (randomCapitalLetterPos == digitPos)
            randomCapitalLetterPos = random.Next() % length;

        while (randomNonAlphanumberic == digitPos || randomNonAlphanumberic == randomCapitalLetterPos)
            randomNonAlphanumberic = random.Next() % length;

        for (int i = 0; i < length; i ++)
        {
            if (i == digitPos) builder.Append(RandomDigit());
            else if (i == randomCapitalLetterPos) builder.Append(RandomCapitalLetter());
            else if (i == randomNonAlphanumberic) builder.Append(RandomSpecial());
            else
            {
                switch(random.Next() % 4)
                {
                    case 0:
                        builder.Append(RandomLowercaseLetter());
                        break;
                    case 1:
                        builder.Append(RandomCapitalLetter());
                        break;
                    case 2:
                        builder.Append(RandomDigit());
                        break;
                    case 3:
                        builder.Append(RandomSpecial());
                        break;
                }
            }
        }

        return builder.ToString();
    }

    public static async Task SeedUsersRoles(UserManager<User> userManager, RoleManager<UserRole> roleManager, TournamentOrganizerDbContext dbContext)
    {
        await SeedRoles(roleManager);
        await SeedUsers(userManager, roleManager, dbContext);
    }

    static async Task SeedRoles(RoleManager<UserRole> roleManager)
    {
        if (await roleManager.Roles.CountAsync() != 0) return;

        await roleManager.CreateAsync(new() { Name = "Student" });
        await roleManager.CreateAsync(new() { Name = "Teacher" });
        await roleManager.CreateAsync(new() { Name = "Parent" });
        await roleManager.CreateAsync(new() { Name = "Admin" });
    }

    static string Username(UserDTO user)
    {
        return user.FirstName.ToLower() + "_" + user.LastName.ToLower();
    }

    static async Task FixPasswords()
    {
        string text = await File.ReadAllTextAsync(UsersJsonPath);
        List<UserDTO> userDTOs = JsonSerializer.Deserialize<List<UserDTO>>(text)!;

        foreach (UserDTO dto in userDTOs)
        {
            if (dto.Password != null && dto.Password.Trim() != string.Empty)
                continue;

            dto.Password = GeneratePassword(20);
        }

        await File.WriteAllTextAsync(UsersJsonPath, JsonSerializer.Serialize(userDTOs));
    }

    static async Task SeedUsers(UserManager<User> userManager, RoleManager<UserRole> roleManager, TournamentOrganizerDbContext dbContext)
    {
        await FixPasswords();

        string text = await File.ReadAllTextAsync("../TournamentOrganizer.Seeding/Data/users.json");

        List<UserDTO> userDTOs = JsonSerializer.Deserialize<List<UserDTO>>(text)!;
        List<Followable> followables = new();

        foreach (UserDTO dto in userDTOs)
        {
            string username = Username(dto);
            if ((await userManager.FindByNameAsync(username)) != null) continue;

            Followable followable = new()
            {
                FollowableType = Infrastructure.Data.Enums.FollowableType.User
            };

            dbContext.Add(followable);
            followables.Add(followable);
        }

        int i = 0;

        Dictionary<User, string[]> users = new();

        foreach (UserDTO dto in userDTOs)
        {
            if (dto.Password == "")
                dto.Password = GeneratePassword(20);

            string username = Username(dto);
            if ((await userManager.FindByNameAsync(username)) != null) continue;

            User currUser = new()
            {
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Nickname = dto.Nickname,
                Class = dto.Class,
                Grade = dto.Grade,
                Public = dto.Public,
                Active = dto.Active,
                UserName = username,
                Followable = followables[i ++],
                CreationDate = DateTime.UtcNow
            };

            IdentityResult result = await userManager.CreateAsync(currUser, dto.Password);

            if (!result.Succeeded)
            {
                Console.WriteLine("User creation failed with the following errors:");

                foreach (var err in result.Errors)
                    Console.WriteLine(err.Code + " -> " + err.Description);

                System.Console.WriteLine("Password: " + dto.Password);

                throw new Exception();
            }

            users.Add(currUser, dto.Roles);
        }

        foreach (var kv in users)
        {
            foreach (var role in kv.Value)
            {
                if (await roleManager.RoleExistsAsync(role))
                    await userManager.AddToRoleAsync((await userManager.FindByNameAsync(kv.Key.UserName!))!, role);
                else Console.WriteLine($"Role {role} doesn't exist!");
            }
        }
    }
}