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
public class ProfileController : ControllerBase
{
    #region Ctor
    private readonly IProfileServices _profileServices;
    public ProfileController(IProfileServices profileServices)
    {
        _profileServices = profileServices;
    }
    #endregion

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateWithPatch([FromRoute] string id, CancellationToken cancellationToken, [FromBody] JsonPatchDocument<UsersModel> request)
    {
        var response = await _profileServices.UpdateWithPatch(id, cancellationToken, request);
        return response.status == ResultEnum.Success ? Ok(response) : BadRequest(response);
    }

    [HttpGet("myData")]
    public async Task<IActionResult> GetSingleDataById()
    {
        var response = await _profileServices.GetMyData();
        return response.status == ResultEnum.Success ? Ok(response) : BadRequest(response);
    }
}