using Bulleteo.ApiService;
using Bulleteo.Domain.Repositories;
using Bulleteo.Infrastructure;
using Bulleteo.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSqlite<BulleteoDBContext>("Data Source=database.db"); 
builder.Services.AddScoped<IForecastRepository, ForecastApiAndSqliteRepository>();
builder.Services.AddScoped<ICityRepository, CitySqliteRepository>();

builder.Services.AddHttpClient("OpenMeteo", client =>
{
    client.BaseAddress = new Uri("https://api.open-meteo.com/v1/forecast");
});

// Add services to the container.
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => "API service is running. Navigate to /api/v1/forecasts to see sample data.");

app.MapBulleteoApi();

app.MapDefaultEndpoints();

app.Run();
