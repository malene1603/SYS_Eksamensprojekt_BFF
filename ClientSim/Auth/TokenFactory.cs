using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ClientSim.Auth;

public static class TokenFactory
{
    public static string Create(string role)
    {
        var key = Environment.GetEnvironmentVariable("JWT_KEY") ?? ReadFromDotEnv()
            ?? throw new InvalidOperationException("JWT_KEY mangler (miljøvariabel eller .env)");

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

    private static string? ReadFromDotEnv() =>
        File.Exists(".env")
            ? File.ReadAllLines(".env").FirstOrDefault(line => line.StartsWith("JWT_KEY="))?[8..]
            : null;
}