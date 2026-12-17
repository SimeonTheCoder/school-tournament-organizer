using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TournamentOrganizer.API.Controllers.Models;
using TournamentOrganizer.API.Models;
using TournamentOrganizer.Core.Contracts;
using TournamentOrganizer.Core.Contracts.CrudOperations;
using TournamentOrganizer.Core.Exceptions;
using TournamentOrganizer.Infrastructure.Data.Enums;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class TournamentsController : ControllerBase
{
    private readonly ITournamentService service;
    private readonly IUserService userService;
    private readonly ISportService sportService;

    public TournamentsController(ITournamentService service, IUserService userService, ISportService sportService)
    {
        this.service = service;
        this.userService = userService;
        this.sportService = sportService;
    }

    [HttpGet("")]
    public async Task<IActionResult> All()
    {
        bool fetchDisabled = Request.HttpContext.User.IsInRole("Admin");

        List<Tournament> response = await service.GetAll(includeDisabled: fetchDisabled);
        return Ok(response.Select(s => new TournamentResponseDTO(s)));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        bool fetchDisabled = Request.HttpContext.User.IsInRole("Admin");

        try
        {
            Tournament response = await this.service.GetById(id, includeDisabled: fetchDisabled);
            return Ok(new TournamentResponseDTO(response));
        }
        catch (NotFoundException)
        {
            return NotFound($"Tournament with id {id} not found!");
        }
    }

    [HttpPost("add")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Add([FromBody] TournamentFormViewModel model)
    {
        TournamentFormat tournamentFormat;

        if (!Enum.TryParse(model.TournamentFormat, out tournamentFormat))
            return BadRequest("Invalid tournament format!");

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

        Sport sport;

        try
        {
            sport = await sportService.GetById(model.SportId!);
        }
        catch(NotFoundException)
        {
            return BadRequest($"Sport with id {model.SportId} doesn't exist!");
        }

        Tournament tournament = new()
        {
            Title = model.Title,
            TournamentFormat = tournamentFormat,
            CreatedByUser = addedByUser,
            Start = model.Start,
            End = model.End,
            Capacity = model.Capacity,
            IsPublic = model.IsPublic,
            Sport = sport
        };

        try
        {
            await service.Add(tournament);
            return Created();
        }
        catch (AlreadyExsistsException)
        {
            return BadRequest("Tournament already exists!");
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/remove")]
    public async Task<IActionResult> DisableTournament(string id)
    {
        try
        {
            await service.SetStateById(id, false);
            return Ok();
        }
        catch (NotFoundException)
        {
            return NotFound($"Tournament with id {id} not found!");
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/restore")]
    public async Task<IActionResult> EnableTournament(string id)
    {
        try
        {
            await service.SetStateById(id, true);
            return Ok();
        }
        catch (NotFoundException)
        {
            return NotFound($"Tournament with id {id} not found!");
        }
    }
}