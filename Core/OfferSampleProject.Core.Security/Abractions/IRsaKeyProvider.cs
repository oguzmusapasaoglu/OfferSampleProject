using Microsoft.IdentityModel.Tokens;

namespace OfferSampleProject.Core.Security.Abractions;
public interface IRsaKeyProvider
{
    RsaSecurityKey PrivateKey { get; }
    RsaSecurityKey PublicKey { get; }
}