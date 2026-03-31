using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using OfferSampleProject.Core.Common.Helper;
using OfferSampleProject.Core.Security.Attributes;
using OfferSampleProject.Domain.Authentication.Application.Models;
using OfferSampleProject.Domain.Authentication.Application.Services.Interfaces;

namespace OfferSampleProject.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthenticationController : ControllerBase
{
    #region Ctor
    private IUserAuthenticationService _service;
    public AuthenticationController(IUserAuthenticationService service)
    {
        _service = service;
    }
    #endregion

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginRequestModel requestModel)
    {
        var result = await _service.UserLogin(requestModel);
        if (result.status != ResultEnum.Success)
            return BadRequest(result);
        return Ok(result.ToJson());
    }

    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken()
    {
        var result = await _service.RefreshToken();
        if (result.status != ResultEnum.Success)
            return BadRequest(result);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("password-reset")]
    public async Task<IActionResult> PasswordReset([FromBody] string eMail)
    {
        var servicesResponse = await _service.UserPasswordReset(eMail);
        if (servicesResponse.IsSuccess)
            return Ok(servicesResponse.Message);
        else
            return BadRequest(servicesResponse.Message);
    }

    [OpaqueAuthorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var servicesResponse = await _service.GetLoggedUserInfo(Request);
        if (servicesResponse.status == ResultEnum.Success && servicesResponse.result.data is not null)
            return Ok(servicesResponse.result);
        else
            return BadRequest(servicesResponse.messageList.First());
    }

    [OpaqueAuthorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePass([FromBody] UserPasswordChangeModel model)
    {
        var servicesResponse = await _service.UserPasswordChange(model);
        if (servicesResponse.IsSuccess)
            return Ok(servicesResponse.Message);
        else
            return BadRequest(servicesResponse.Message);
    }
}