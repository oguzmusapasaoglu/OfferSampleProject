using Microsoft.AspNetCore.Mvc;

using OfferSampleProject.Core.Security.Attributes;
using OfferSampleProject.Domain.OfferTriger.Application.Abstractions;
using OfferSampleProject.Domain.OfferTriger.Libraries.Models;

namespace OfferSampleProject.Controllers;

[ApiController]
[Route("[controller]")]
[OpaqueAuthorize]
public sealed class OfferTriggerHistoryController : ControllerBase
{
    private readonly IOfferTriggerHistoryServices _service;

    public OfferTriggerHistoryController(IOfferTriggerHistoryServices service)
    {
        _service = service;
    }

    [HttpGet("{id}")]
    [AdminOnly]
    public async Task<IActionResult> GetById([FromRoute] string id,
        CancellationToken ct)
    {
        var result = await _service.GetSingleDataById(id, ct);
        return Ok(result);
    }
    /// <summary>
    /// Tekil kayıt – OfferId üzerinden
    /// </summary>
    [HttpGet("{OfferId}")]
    [AdminOnly]
    public async Task<IActionResult> GetByOfferId([FromRoute] string OfferId,
        CancellationToken ct)
    {
        var result = await _service.GetByOfferIdAsync(OfferId, ct);
        return Ok(result);
    }

    /// <summary>
    /// Filtreli listeleme
    /// </summary>
    [HttpPost("filter")]
    [AdminOnly]
    public async Task<IActionResult> GetByFilter(
        [FromBody] OfferTriggerHistoryFilterModel request,
        CancellationToken ct)
    {
        var result = await _service.GetByFilterAsync(request, ct);
        return Ok(result);
    }
}
