using BandService.Api.Dtos;
using BandService.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BandService.Api.Controllers;

/// <summary>
/// Die Endpoints unter /bands. Fehler wie „Datenbank weg“ behandelt der ErrorHandler, nicht der Controller.
/// </summary>
[ApiController]
[Route("bands")]
public class BandsController(BandsService service) : ControllerBase
{
    /// <summary>US2: Alle Bands auslesen.</summary>
    [HttpGet]
    public async Task<ActionResult<BandListResponse>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await service.GetAllAsync(cancellationToken));
    }

    // US1 (Leart): hier kommt [HttpPost] dazu.
}
