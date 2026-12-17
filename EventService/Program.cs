using EventService.Domain;
using EventService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Tilføjer controllere og konfigurerer den simulerede forsinkelse.
builder.Services.AddControllers();
builder.Services.Configure<FaultOptions>(builder.Configuration.GetSection("Fault"));

// Registrerer repository med testdata i hukommelsen.
builder.Services.AddSingleton<IEventRepository, InMemoryEventRepository>();

var app = builder.Build();

// Tilføjer middleware, der simulerer netværksforsinkelse.
app.UseMiddleware<LatencyMiddleware>();

app.MapControllers();

app.Run();
