using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TravelingApp.Api.DependencyInjection;
using TravelingApp.Api.Middleware;
using TravelingApp.Application.DependencyInjection;
using TravelingApp.Infrastructure.Context;
using TravelingApp.Infrastructure.DependencyInjection;
using TravelingApp.Infrastructure.Seeding;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation(builder.Configuration)
    .AddAttributedServices("TravelingApp");

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TravelingAppDbContext>();
    await db.Database.MigrateAsync();

    var seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
    await seeder.SeedAsync();
}

app.UseMiddleware<ValidationExceptionMiddleware>();

app.UseCors("AllowAllOrigins");

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => options.WithTitle("TravelingApp API").DisableAgent());
}
else if (app.Environment.IsProduction())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapGet("/docs", () => Results.Content("""
        <!doctype html>
        <html lang="es">
        <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>TravelingApp API</title>
        </head>
        <body style="margin: 0">
            <redoc spec-url="/openapi/v1.json" disable-telemetry="true"></redoc>
            <script type="module" src="https://cdn.jsdelivr.net/npm/redoc@3.2.0/bundles/redoc.standalone.js"
                integrity="sha384-soePwl0x1c2YjeKh+y64SAmVdaWUku+jlcELfXN/40dlTLEP+0/c3Bn+NrkOjL19" crossorigin="anonymous"></script>
        </body>
        </html>
        """, "text/html; charset=utf-8"))
        .AllowAnonymous()
        .ExcludeFromDescription();
}

app.MapControllers();

app.Run();
