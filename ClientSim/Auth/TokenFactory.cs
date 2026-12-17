using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ClientSim.Auth;

// Opretter JWT-tokens til test af de forskellige brugerroller.
public static class TokenFactory
{
    public static string Create(string role)
    {
        // Henter signeringsnøglen fra miljøvariablen eller .env-filen.
        var key = Environment.GetEnvironmentVariable("JWT_KEY") ?? ReadFromDotEnv()
            ?? throw new InvalidOperationException("JWT_KEY mangler (miljøvariabel eller .env)");

        // Opretter et token med samme issuer, audience og nøgle som BFF'en.
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "event-bff",
            Audience = "event-bff",
            Subject = new ClaimsIdentity([new Claim("sub", "demo-user"), new Claim("role", role)]),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256)
        });
    }

    // Læser JWT_KEY fra .env-filen, hvis den findes.
    private static string? ReadFromDotEnv() =>
        File.Exists(".env")
            ? File.ReadAllLines(".env").FirstOrDefault(line => line.StartsWith("JWT_KEY="))?[8..]
            : null;
}