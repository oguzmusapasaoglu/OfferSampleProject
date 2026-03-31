using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

using OfferSampleProject.Core.Common.Helper;
using OfferSampleProject.Core.Security.Attributes;
using OfferSampleProject.Domain.Offer.Application.Services.Abractions;
using OfferSampleProject.Domain.Offer.Libraries.Models;

namespace OfferSampleProject.Controllers;

[ApiController]
[OpaqueAuthorize]
[Route("[controller]")]
public sealed class OfferController : ControllerBase
{
    private readonly IOfferService _service;

    public OfferController(IOfferService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OfferCreateOrUpdateModel request, CancellationToken cancellationToken)
    {
        var result = await _service.Create(request, cancellationToken);
        return result.status == ResultEnum.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] OfferCreateOrUpdateModel request, CancellationToken cancellationToken)
    {
        var result = await _service.Update(id, request, cancellationToken);
        return result.status== ResultEnum.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Patch([FromRoute] string id, [FromBody] JsonPatchDocument<OfferModel> request, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateWithPatch(id, cancellationToken, request);
        return result.status == ResultEnum.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] string id)
    {
        var result = await _service.GetSingleDataByIdForUser(id);
        return Ok(result);
    }

    [HttpPost("myOffers")]
    public async Task<IActionResult> GetMyQuotation([FromBody] OfferFilterModel request)
    {
        var result = await _service.GetMyOfferData(request);
        return Ok(result);
    }

    #region Admin Only
    [HttpPost("filter")]
    [AdminOnly]
    public async Task<IActionResult> GetDataByFilterForAdmin([FromBody] OfferFilterModel request)
    {
        var result = await _service.GetDataByFilterForAdmin(request);
        return Ok(result);
    }

    [HttpPost("single")]
    [AdminOnly]
    public async Task<IActionResult> GetSingleDataByFilterForAdmin([FromBody] OfferFilterModel request)
    {
        var result = await _service.GetSingleDataByFilterForAdmin(request);
        return Ok(result);
    }

    [HttpGet("admin/{id}")]
    [AdminOnly]
    public async Task<IActionResult> GetByIdForAdmin([FromRoute] string id)
    {
        var result = await _service.GetSingleDataByIdForAdmin(id);
        return Ok(result);
    }
    #endregion
}
