using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using OfferSampleProject.Core.Security.Abractions;

using System.Security.Cryptography;
// RsaKeyProvider – PEM formatlı anahtar çiftini tutar


namespace OfferSampleProject.Core.Security.Services;

public sealed class RsaKeyProvider : IRsaKeyProvider
{
    public RsaSecurityKey PrivateKey { get; }
    public RsaSecurityKey PublicKey { get; }

    // DI ile IConfiguration ve IWebHostEnvironment alınır
    public RsaKeyProvider(IConfiguration configuration, IWebHostEnvironment env)
    {
        if (configuration is null) throw new ArgumentNullException(nameof(configuration));
        if (env is null) throw new ArgumentNullException(nameof(env));

        // appsettings.json’dan key pathlerini al
        var privateKeyRelative = configuration["RsaKeys:PrivateKeyPath"];
        var publicKeyRelative = configuration["RsaKeys:PublicKeyPath"];

        if (string.IsNullOrWhiteSpace(privateKeyRelative) || string.IsNullOrWhiteSpace(publicKeyRelative))
            throw new InvalidOperationException("RSA key paths are not configured in appsettings.json.");

        var privateKeyPath = Path.Combine(env.ContentRootPath, privateKeyRelative);
        var publicKeyPath = Path.Combine(env.ContentRootPath, publicKeyRelative);

        if (!File.Exists(privateKeyPath))
            throw new FileNotFoundException("Private RSA key file not found", privateKeyPath);

        if (!File.Exists(publicKeyPath))
            throw new FileNotFoundException("Public RSA key file not found", publicKeyPath);

        var privateKeyPem = File.ReadAllText(privateKeyPath);
        var publicKeyPem = File.ReadAllText(publicKeyPath);

        // RSA key’leri oluştur
        var rsaPriv = RSA.Create();
        rsaPriv.ImportFromPem(privateKeyPem);
        PrivateKey = new RsaSecurityKey(rsaPriv);

        var rsaPub = RSA.Create();
        rsaPub.ImportFromPem(publicKeyPem);
        PublicKey = new RsaSecurityKey(rsaPub);
    }
}