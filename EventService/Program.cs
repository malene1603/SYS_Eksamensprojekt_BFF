using EventService.Domain;
using EventService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.Configure<FaultOptions>(builder.Configuration.GetSection("Fault"));
builder.Services.AddSingleton<IEventRepository, InMemoryEventRepository>();

var app = builder.Build();

app.UseMiddleware<LatencyMiddleware>();
app.MapControllers();

app.Run();
