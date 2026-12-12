using Bff.Application;
using Bff.Clients;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpClient<EventServiceClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["EventService:BaseUrl"] ?? "http://localhost:5001"));
builder.Services.AddHttpClient<VenueServiceClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["VenueService:BaseUrl"] ?? "http://localhost:5002"));
    
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<DownstreamCall>();
builder.Services.AddScoped<MobileProgrammeService>();
builder.Services.AddScoped<DashboardService>();

var app = builder.Build();

app.MapControllers();

app.Run();

public partial class Program { }