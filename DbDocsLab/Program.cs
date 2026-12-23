using DbDocsLab.App.Data;
using DbDocsLab.App.Repositories;
using DbDocsLab.App.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string? connectionString = Environment.GetEnvironmentVariable("DBDOCS_CONNECTION");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Задайте переменную DBDOCS_CONNECTION.");
}

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<ProjectRepository>();
builder.Services.AddScoped<ProjectService>();
builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();
app.Run();