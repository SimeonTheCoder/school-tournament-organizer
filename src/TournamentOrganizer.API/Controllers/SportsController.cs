using Microsoft.AspNetCore.Mvc;
using TournamentOrganizer.API.Models;
using TournamentOrganizer.Core.Contracts.CrudOperations;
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
}