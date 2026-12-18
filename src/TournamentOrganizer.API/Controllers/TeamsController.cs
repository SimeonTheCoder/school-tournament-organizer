using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TournamentOrganizer.API.Models;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Core.Contracts.CrudOperations;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class TeamsController : ControllerBase
{
    private readonly ITeamService service;
    private readonly IUserService userService;

    public TeamsController(ITeamService service, IUserService userService)
    {
        this.service = service;
        this.userService = userService;
    }

    [HttpGet("")]
    public async Task<IActionResult> All()
    {
        bool fetchDisabled = Request.HttpContext.User.IsInRole("Admin");

        List<Team> response = await service.GetAll(includeDisabled: fetchDisabled);
        return Ok(response.Select(t => new TeamResponseDTO(t)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        bool fetchDisabled = Request.HttpContext.User.IsInRole("Admin");

        try
        {
            Team response = await this.service.GetById(id, includeDisabled: fetchDisabled);
            return Ok(new TeamResponseDTO(response));
        }
        catch (NotFoundException)
        {
            return NotFound($"Tournament with id {id} not found!");
        }
    }

    [HttpPost("add")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Add([FromBody] TeamFormViewModel model)
    {
        User addedByUser;

        try
        {
            string id = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            addedByUser = await userService.GetById(id);
        }
        catch (NotFoundException)
        {
            return BadRequest("User doesn't exist!");
        }

        Team team = new()
        {
            Name = model.Name,
            CreatedByUser = addedByUser
        };

        try
        {
            await service.Add(team);
            return Created();
        }
        catch (AlreadyExsistsException)
        {
            return BadRequest("Team already exists!");
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/remove")]
    public async Task<IActionResult> DisableTeam(string id)
    {
        try
        {
            await service.SetStateById(id, false);
            return Ok();
        }
        catch (NotFoundException)
        {
            return NotFound($"Team with id {id} not found!");
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/restore")]
    public async Task<IActionResult> EnableTeam(string id)
    {
        try
        {
            await service.SetStateById(id, true);
            return Ok();
        }
        catch (NotFoundException)
        {
            return NotFound($"Team with id {id} not found!");
        }
    }
}