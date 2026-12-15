using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TournamentOrganizer.API.Controllers.Models;
using TournamentOrganizer.API.Models;
using TournamentOrganizer.Core.Contracts.CrudOperations;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Infrastructure.Data.Enums;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class SportsController : ControllerBase
{
    private readonly ISportService service;

    public SportsController(ISportService service)
    {
        this.service = service;
    }

    [HttpGet("")]
    public async Task<IActionResult> All()
    {
        bool fetchDisabled = Request.HttpContext.User.IsInRole("Admin");

        List<Sport> response = await service.GetAll(includeDisabled: fetchDisabled);
        return Ok(response.Select(s => new SportResponseDTO(s)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        bool fetchDisabled = Request.HttpContext.User.IsInRole("Admin");

        try
        {
            Sport response = await this.service.GetById(id, includeDisabled: fetchDisabled);
            return Ok(new SportResponseDTO(response));
        }
        catch (NotFoundException)
        {
            return NotFound($"Sport with id {id} not found!");
        }
    }

    [HttpPost("add")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Add([FromBody] SportFormViewModel model)
    {
        ScoringType scoringType;

        if (!Enum.TryParse(model.ScoringType, out scoringType))
        {
            return BadRequest("Invalid scoring type!");
        }

        Sport sport = new()
        {
            Name = model.Name,
            ScoringType = scoringType,
            AddedOn = DateTime.UtcNow,
            AddedByUser = null,
        };

        try
        {
            await service.Add(sport);
            return Created();
        }
        catch (AlreadyExsistsException)
        {
            return BadRequest("Sport already exists!");
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/remove")]
    public async Task<IActionResult> DisableSport(string id)
    {
        try
        {
            await service.DisableById(id);
            return Ok();
        }
        catch (NotFoundException)
        {
            return NotFound($"Sport with id {id} not found!");
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/delete")]
    public async Task<IActionResult> DeleteSport(string id)
    {
        try
        {
            await service.RemoveById(id);
            return Ok();
        }
        catch (NotFoundException)
        {
            return NotFound($"Sport with id {id} not found!");
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/restore")]
    public async Task<IActionResult> EnableSport(string id)
    {
        try
        {
            await service.RestoreById(id);
            return Ok();
        }
        catch (NotFoundException)
        {
            return NotFound($"Sport with id {id} not found!");
        }
    }
}