using VenueService.Domain;
using VenueService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.Configure<FaultOptions>(builder.Configuration.GetSection("Fault"));
builder.Services.AddSingleton<IVenueRepository, InMemoryVenueRepository>();

var app = builder.Build();

app.UseMiddleware<LatencyMiddleware>();
app.MapControllers();

app.Run();