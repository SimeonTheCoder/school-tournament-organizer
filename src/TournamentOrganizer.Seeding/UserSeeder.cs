using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TournamentOrganizer.Infrastructure;
using TournamentOrganizer.Infrastructure.Data;
using TournamentOrganizer.Infrastructure.Data.Models;
using TournamentOrganizer.Seeding.Models;

namespace TournamentOrganizer.Seeding;

public class UserSeeder
{
    readonly static string AllowedChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_+;*^&%#@!()";

    static string GeneratePassword(int length)
    {
        Random random = new();

        StringBuilder builder = new();

        for (int i = 0; i < length; i ++)
            builder.Append(AllowedChars[random.Next() % AllowedChars.Length]);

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

    static async Task SeedUsers(UserManager<User> userManager, RoleManager<UserRole> roleManager, TournamentOrganizerDbContext dbContext)
    {
        string text = await File.ReadAllTextAsync("../TournamentOrganizer.Seeding/Data/users.json");

        List<UserDTO> userDTOs = JsonSerializer.Deserialize<List<UserDTO>>(text)!;
        List<Followable> followables = new();

        foreach (UserDTO dto in userDTOs)
        {
            string username = (dto.Nickname == "" ? dto.FirstName.ToLower() + "_" + dto.LastName.ToLower() : dto.Nickname)!;
            if ((await userManager.FindByNameAsync(username)) != null) continue;

            Followable followable = new()
            {
                FollowableType = Infrastructure.Data.Enums.FollowableType.User
            };

            dbContext.Add(followable);
            followables.Add(followable);
        }

        await dbContext.SaveChangesAsync();

        int i = 0;

        List<User> users = new();

        foreach (UserDTO dto in userDTOs)
        {
            if (dto.Password == "")
            {
                dto.Password = GeneratePassword(20);
                Console.WriteLine(dto.Password);
            }

            string username = (dto.Nickname == "" ? dto.FirstName.ToLower() + "_" + dto.LastName.ToLower() : dto.Nickname)!;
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

            users.Add(currUser);
            await userManager.CreateAsync(currUser, dto.Password);
        }

        await dbContext.SaveChangesAsync();

        i = 0;

        foreach (UserDTO dto in userDTOs)
        {
            string username = (dto.Nickname == "" ? dto.FirstName.ToLower() + "_" + dto.LastName.ToLower() : dto.Nickname)!;
            if ((await userManager.FindByNameAsync(username)) != null) continue;

            User currUser = users[i++];

            await userManager.CreateAsync(currUser, dto.Password);

            if (await roleManager.RoleExistsAsync(dto.Role))
                await userManager.AddToRoleAsync(currUser, dto.Role);
            else
                System.Console.WriteLine("Role don't exist ye twat!");
        }

        await dbContext.SaveChangesAsync();
    }
}