using Microsoft.EntityFrameworkCore;
using Omedicall.Api.Extensions;
using Omedicall.Api.Features.Auth;
using Omedicall.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Configure connection string
var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? "Server=localhost;Port=5432;Database=omedicall;User Id=omedicall;Password=omedicall;";
builder.Services.AddDbContext<OmedicallDbContext>(o => o.UseNpgsql(connectionString));

// Configure services
builder.AddApiServices();
builder.AddOmedicallJwtAuth();
builder.Services.AddScoped<LoginHandler>();

var app = builder.Build();

// Configure middleware
app.MapApiEndpoints();

// Initialize database
await app.InitializeOmedicallDatabaseAsync();

app.Run();
