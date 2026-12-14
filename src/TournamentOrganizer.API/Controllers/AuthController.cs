using System.Security.Authentication;
using Microsoft.AspNetCore.Mvc;
using TournamentOrganizer.API.Models;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Core.Exceptions;

namespace TournamentOrganizer.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService authService;

    public AuthController(IAuthService authService)
    {
        this.authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginFormViewModel loginForm)
    {
        try
        {
            string token = await authService.Login(loginForm.Email, loginForm.Password);

            CookieOptions cookieOptions = new()
            {
                HttpOnly = true
            };

            Response.Cookies.Append("token", token, cookieOptions);
            return Ok();
        }
        catch (NotFoundException)
        {
            return NotFound("User not found!");
        }
        catch (InvalidCredentialException ice)
        {
            return Unauthorized(ice.Message);
        }
    }
}