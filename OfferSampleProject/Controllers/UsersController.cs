using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

using OfferSampleProject.Core.Common.Helper;
using OfferSampleProject.Core.Security.Attributes;
using OfferSampleProject.Domain.Users.Application.Services.Abractions;
using OfferSampleProject.Domain.Users.Libraries.Models;

namespace OfferSampleProject.Controllers;

[ApiController]
[OpaqueAuthorize]
[Route("[controller]")]
public sealed class UsersController : ControllerBase
{
    #region Ctor
    private readonly IUsersService _usersService;
    public UsersController(IUsersService usersService)
    {
        _usersService = usersService;
    }
    #endregion

    [HttpPost("create")]
    [AdminOnly]
    public async Task<IActionResult> Create([FromBody] UsersCreateModel model, CancellationToken cancellationToken)
    {
        var result = await _usersService.Create(model, cancellationToken);
        if (result.status != ResultEnum.Success)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpPatch("{id}")]
    [AdminOnly]
    public async Task<IActionResult> UpdateWithPatch([FromRoute] string id, CancellationToken cancellationToken, [FromBody] JsonPatchDocument<UsersModel> request)
    {
        var response = await _usersService.UpdateWithPatch(id, cancellationToken, request);
        return response.status == ResultEnum.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPost("filter")]
    [AdminOnly]
    public async Task<IActionResult> GetDataByFilter([FromBody] UsersFilterModel request)
    {
        var response = await _usersService.GetDataByFilter(request);
        return response.status == ResultEnum.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPost("single")]
    [AdminOnly]
    public async Task<IActionResult> GetSingleDataByFilter([FromBody] UsersFilterModel request)
    {
        var response = await _usersService.GetSingleDataByFilter(request);
        return response.status == ResultEnum.Success ? Ok(response) : BadRequest(response);
    }

    [HttpGet("{id}")]
    [AdminOnly]
    public async Task<IActionResult> GetSingleDataById([FromRoute] string id)
    {
        var response = await _usersService.GetSingleDataById(id);
        return response.status == ResultEnum.Success ? Ok(response) : BadRequest(response);
    }
}
