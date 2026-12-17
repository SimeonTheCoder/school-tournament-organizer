using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TournamentOrganizer.API.Models;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService service;

    public UsersController(IUserService userService)
    {
        this.service = userService;
    }

    [HttpGet("")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        List<User> users = await service.GetAll(true);
        List<UserResponseDTO> userDTOs = new();

        foreach (var user in users)
        {
            userDTOs.Add(new(user)
            {
                Roles = (await service.GetRoles(user)).ToArray()
            });
        }

        return Ok(userDTOs);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        bool fetchDisabled = Request.HttpContext.User.IsInRole("Admin");

        try
        {
            User user = await service.GetById(id, includeDisabled: fetchDisabled);

            return Ok(
                new UserResponseDTO(user)
                {
                    Roles = (await service.GetRoles(user)).ToArray()
                }
            );
        }
        catch (NotFoundException)
        {
            return NotFound($"User with id {id} not found!");
        }
    }

    [HttpPost("{id}/disable")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Disable(string id)
    {
        try
        {
            await service.SetStateById(id, false);
            return Ok();
        }
        catch (NotFoundException)
        {
            return NotFound($"User with id {id} not found!");
        }
    }

    [HttpPost("{id}/restore")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Restore(string id)
    {
        try
        {
            await service.SetStateById(id, true);
            return Ok();
        }
        catch (NotFoundException)
        {
            return NotFound($"User with id {id} not found!");
        }
    }
}