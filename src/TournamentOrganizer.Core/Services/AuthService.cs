using Microsoft.AspNetCore.Identity;
using TournamentOrganizer.Core.Auth;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Core.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<User> userManager;
    private readonly ITokenGenerator tokenCreator;
    private readonly IUserService userService;

    public AuthService(UserManager<User> userManager, ITokenGenerator tokenCreator, IUserService userService)
    {
        this.userManager = userManager;

        this.tokenCreator = tokenCreator;
        this.userService = userService;
    }

    public async Task<string> Login(string email, string password)
    {
        User user = await userService.GetByEmail(email);
        PasswordVerificationResult passwordVerificationResult = userManager.PasswordHasher.VerifyHashedPassword(user, user.PasswordHash!, password);

        if (passwordVerificationResult == PasswordVerificationResult.Failed)
            throw new IncorrectCredentialsException();
        
        return tokenCreator.Create(user.Id, user.Email!, await userService.GetRoles(user));
    }
}               