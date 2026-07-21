using System.Text.RegularExpressions;
using CHUBBbackend.Application;
using CHUBBbackend.Application.Abstractions;
using CHUBBbackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

const string FrontendCorsPolicy = "Frontend";

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Allow any origin matching a pattern from config (e.g. your domain and its
// subdomains) to call the API. This means new subdomains/environments (staging,
// preview, www, etc.) just work without a code change - but random third-party
// sites still get blocked, unlike AllowAnyOrigin(). See Cors:AllowedOriginPatterns
// in appsettings.json / appsettings.Development.json.
var allowedOriginPatterns = builder.Configuration
    .GetSection("Cors:AllowedOriginPatterns")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
    options.AddPolicy(FrontendCorsPolicy, policy => policy
        .SetIsOriginAllowed(origin => allowedOriginPatterns.Any(pattern =>
            Regex.IsMatch(origin, pattern, RegexOptions.IgnoreCase)))
        .AllowAnyHeader()
        .AllowAnyMethod()));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

// Add DbContext with SQL Server connection string from appsettings.json
builder.Services.AddDbContext<ChubbApacContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Chubb_APAC")));

// Infrastructure implements the Application-layer abstraction; PolicyDashboardService
// only ever depends on IPolicyRepository, never on ChubbApacContext directly.
builder.Services.AddScoped<IPolicyRepository, PolicyRepository>();
builder.Services.AddScoped<IPolicyDashboardService, PolicyDashboardService>();

// Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Apply any pending EF Core migrations on startup so the database schema
// (including brand-new tables) is created automatically if it doesn't exist yet.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<ChubbApacContext>().Database.Migrate();
}

// Configure the HTTP request pipeline.
// Enable Swagger in Development or when ENABLE_SWAGGER environment variable is set (useful for containers)
if (app.Environment.IsDevelopment() || builder.Configuration["ENABLE_SWAGGER"] == "true")
{
    app.UseSwagger();
    app.UseSwaggerUI(); // serves the UI at /swagger
}

app.UseHttpsRedirection();

app.UseCors(FrontendCorsPolicy);

app.UseAuthorization();

app.MapControllers();

app.Run();