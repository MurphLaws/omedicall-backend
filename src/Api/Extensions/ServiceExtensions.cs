using System.Reflection;
using FluentValidation;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using Omedicall.Api.Features.Auth;
using Omedicall.Api.Features.Catalog;
using Omedicall.Api.Features.Content;
using Omedicall.Api.Features.Notifications;
using Omedicall.Api.Features.Patients;
using Omedicall.Api.Features.Providers;
using Omedicall.Api.Infrastructure;
using Omedicall.Api.Services;
using Scalar.AspNetCore;

namespace Omedicall.Api.Extensions;

public static class ServiceExtensions
{
    public static WebApplicationBuilder AddApiServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddOpenApi();
        builder.Services.AddProblemDetails();
        builder.Services.AddHealthChecks();
        
        builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly, includeInternalTypes: true);

        // Email sending service (log-only in sandbox; swappable to SendGrid/SMTP in production)
        builder.Services.AddScoped<IEmailSender, LogEmailSender>();

        var corsOrigins = builder.Configuration["Cors:AllowedOrigins"];
        builder.Services.AddCors(o => o.AddPolicy("AllowAngularApp", p =>
        {
            if (string.IsNullOrWhiteSpace(corsOrigins))
                p.WithOrigins("http://localhost:4200");
            else if (corsOrigins.Trim() == "*")
                p.AllowAnyOrigin();
            else
                p.WithOrigins(corsOrigins.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

            p.AllowAnyHeader().AllowAnyMethod();
        }));

        return builder;
    }

    public static WebApplication MapApiEndpoints(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }
        
        app.UseCors("AllowAngularApp");
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapHealthChecks("/health");
        
        // Map endpoints by feature
        app.MapAuthEndpoints();
        app.MapAccountVerificationEndpoints();
        app.MapCatalogEndpoints();
        app.MapProvidersEndpoints();
        app.MapPatientsEndpoints();
        app.MapContentEndpoints();
        app.MapNotificationsEndpoints();

        return app;
    }

    public static async Task InitializeOmedicallDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OmedicallDbContext>();
        await db.Database.MigrateAsync();
        await OmedicallSeeder.SeedAsync(db, scope.ServiceProvider);
        await OmedicallSeeder.SeedArticlesAsync(db);
    }
}
