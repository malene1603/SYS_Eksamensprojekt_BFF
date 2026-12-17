using Bff.Application;
using Bff.Clients;
using Bff.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Tilføjer controllere og JWT-baseret adgangskontrol.
builder.Services.AddControllers();
builder.Services.AddJwtAuth(builder.Configuration);

// Opretter HTTP-klienter til kommunikation med de bagvedliggende services.
builder.Services.AddHttpClient<EventServiceClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["EventService:BaseUrl"] ?? "http://localhost:5001"));
builder.Services.AddHttpClient<VenueServiceClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["VenueService:BaseUrl"] ?? "http://localhost:5002"));

// Registrerer caching og de services, der håndterer kald og samler data.
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<DownstreamCall>();
builder.Services.AddScoped<MobileProgrammeService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<AttendeeService>();

var app = builder.Build();

// Aktiverer godkendelse og kontrol af brugerens adgang.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Gør Program tilgængelig for integrationstestene.
public partial class Program { }