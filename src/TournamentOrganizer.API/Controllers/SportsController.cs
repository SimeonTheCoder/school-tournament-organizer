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
        List<Sport> response = await this.service.GetAll();
        return Ok(response.Select(s => new SportResponseDTO(s)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        try
        {
            Sport response = await this.service.GetById(id);
            return Ok(new SportResponseDTO(response));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("add")]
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
}