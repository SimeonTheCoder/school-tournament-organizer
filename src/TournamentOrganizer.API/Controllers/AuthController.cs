using System.Security.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TournamentOrganizer.API.Models;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService authService;
    private readonly IUserService userService;

    public AuthController(IAuthService authService, IUserService userService)
    {
        this.authService = authService;
        this.userService = userService;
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

            User user = await userService.GetByEmail(loginForm.Email);
            UserResponseDTO dto = new(user);
            dto.Roles = (await userService.GetRoles(user)).ToArray();

            return Ok(dto);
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

    [HttpGet("ping")]
    [Authorize(Roles = "Admin,Student,Teacher,Parent")]
    public async Task<IActionResult> Ping()
    {
        return Ok();
    }

    [HttpGet("ping/{role}")]
    [Authorize]
    public async Task<IActionResult> CheckRole(string role)
    {
        if (HttpContext.User.IsInRole(role)) return Ok();
        return Unauthorized("No role");
    }

    [HttpPost("create")]
    public async Task<IActionResult> Register([FromBody] CreateFormViewModel registerForm)
    {
        if (registerForm.Password == null || registerForm.RepeatPassword == null)
            return BadRequest("Missing password field!");

        if (registerForm.RepeatPassword != registerForm.Password)
            return BadRequest("Passwords don't match!");

        User user = new()
        {
            Email = registerForm.Email,
            FirstName = registerForm.FirstName,
            LastName = registerForm.LastName,
            Nickname = registerForm.Nickname,
            UserName = registerForm.FirstName.ToLower() + "_" + registerForm.LastName.ToLower(),
            Grade = registerForm.Grade,
            Class = registerForm.Class
        };

        user.UserName = userService.Username(user);

        int counter = 0;

        while(true)
        {
            try
            {
               User other = await userService.GetByUsername(user.UserName);
               
               //Another user exists, otherwise, an exception would've been raised
               counter ++;
               user.UserName = userService.Username(user) + counter;
            }
            catch(NotFoundException)
            {
                break;
            }
        }

        try
        {
            await userService.Add(user, registerForm.Password);
            
            foreach (var role in registerForm.Roles)
                await userService.AddRole(user, role);

            return Created();
        }
        catch(AlreadyExsistsException aee)
        {
            return BadRequest(aee.Message);
        }
        catch(NotFoundException)
        {
            return BadRequest("Invalid role(s)!");
        }
    }
}