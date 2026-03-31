using OfferSampleProject.Core.Security.Other;

namespace OfferSampleProject.Core.Security.Models;

public sealed class UserSecurityContext
{
    public string UserId { get; init; } = default!;
    public string UserEmail { get; init; } = default!;
    public UserRoleEnum UserRoleData { get; init; } = default!;
    public string SessionId { get; init; } = default!;
}