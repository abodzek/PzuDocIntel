using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using PzuDocIntel.Api.Security;
using PzuDocIntel.Infrastructure;
using PzuDocIntel.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PzuDocIntel API",
        Version = "v1",
        Description = "Konfiguracja projektów, typów dokumentów i schematów ekstrakcji."
    });
});
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<ICurrentUser, DevCurrentUser>();
builder.Services.AddScoped<IProjectAccessService, ProjectAccessService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AdminSpa", policy =>
        policy.WithOrigins(
                "http://localhost:4200",
                "https://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "PzuDocIntel API v1");
        options.RoutePrefix = "swagger";
    });

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DevDataSeeder");
    await db.Database.MigrateAsync();
    await DevDataSeeder.SeedAsync(db, logger);
}

// Keep HTTP profile working without forcing HTTPS redirects in Development.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AdminSpa");
app.MapControllers();

app.Run();

public partial class Program;
