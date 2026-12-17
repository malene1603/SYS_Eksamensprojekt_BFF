using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Bff.Infrastructure;

public static class AuthExtensions
{
    // Tilføjer JWT-baseret adgangskontrol til BFF'en.
    public static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration configuration)
    {
        // Henter den hemmelige nøgle, der bruges til at kontrollere tokens.
        var key = configuration["JWT_KEY"] ?? throw new InvalidOperationException("JWT_KEY mangler");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    // Kontrollerer hvem der har udstedt tokenet.
                    ValidateIssuer = true,
                    ValidIssuer = "event-bff",

                    // Kontrollerer hvem tokenet er beregnet til.
                    ValidateAudience = true,
                    ValidAudience = "event-bff",

                    // Kontrollerer tokenets udløbstid og signatur.
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),

                    // Angiver hvilke felter der bruges til bruger og rolle.
                    NameClaimType = "sub",
                    RoleClaimType = "role",

                    // Tillader ingen ekstra tid ud over tokenets udløbstid.
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization();
        return services;
    }
}