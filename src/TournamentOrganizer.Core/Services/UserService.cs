using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Core.Services;

public class UserService : IUserService
{
    private UserManager<User> userManager;
    private IFollowableService followableService;

    public UserService(UserManager<User> userManager, IFollowableService followableService)
    {
        this.userManager = userManager;
        this.followableService = followableService;
    }

    public async Task Add(User entity, string password)
    {
        if (await userManager.FindByNameAsync(entity.UserName!) != null)
            throw new AlreadyExsistsException("User already exists!");

        Followable followable = new Followable()
        {
            FollowableType = Infrastructure.Data.Enums.FollowableType.User
        };

        await this.followableService.Add(followable);

        entity.Followable = followable;
        entity.FollowableId = followable.Id;

        await userManager.CreateAsync(entity, password);
    }

    public async Task AddRole(User user, string newRole)
    {
        await userManager.AddToRoleAsync(user, newRole);
    }

    public async Task RemoveRole(User user, string role)
    {
        await userManager.RemoveFromRoleAsync(user, role);
    }

    public async Task<User> Disable(User entity)
    {
        entity.Active = false;
        await userManager.UpdateAsync(entity);

        return entity;
    }

    public async Task<User> DisableById(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) throw new NotFoundException("User not found!");

        user.Active = false;
        await userManager.UpdateAsync(user);

        return user;
    }

    public async Task<List<User>> GetAll(bool includeDisabled = false)
    {
        return await userManager.Users.Where(u => u.Active || includeDisabled).ToListAsync();
    }

    public async Task<User> GetById(string id, bool includeDisabled = false)
    {
        var result = await userManager.FindByIdAsync(id);

        if (result == null || (!result.Active && !includeDisabled))
            throw new NotFoundException("User not found!");

        return result;
    }

    public async Task<List<string>> GetRoles(User user)
    {
        return (await userManager.GetRolesAsync(user)).ToList();
    }

    public async Task<User> Restore(User entity)
    {
        entity.Active = true;
        await userManager.UpdateAsync(entity);

        return entity;
    }

    public async Task<User> RestoreById(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) throw new NotFoundException("User not found!");

        user.Active = true;
        await userManager.UpdateAsync(user);

        return user;
    }

    public async Task Update(User entity)
    {
        await userManager.UpdateAsync(entity);
    }

    public async Task<User> GetByEmail(string email)
    {
        var result = await userManager.FindByEmailAsync(email);
        if (result == null) throw new NotFoundException();

        return result;
    }

    public async Task<User> GetByUsername(string username)
    {
        var result = await userManager.FindByNameAsync(username);
        if (result == null) throw new NotFoundException();

        return result;
    }

    public string Username(User user)
    {
        return user.FirstName.ToLower() + "_" + user.LastName.ToLower();
    }
}