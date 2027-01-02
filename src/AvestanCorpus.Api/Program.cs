using AvestanCorpus.Data;
using Microsoft.EntityFrameworkCore;
using AvestanCorpus.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AvestanDbContext>(options =>
    options.UseSqlite("Data Source=avestan.db"));
builder.Services.AddScoped<TeiParserService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapPost("/api/import/yasna-9", async (TeiParserService parser, AvestanDbContext db) =>
{
    var xmlPath = Path.Combine(app.Environment.ContentRootPath, "..", "..", "data", "yasna-09.xml");
    var texts = parser.ParseYasna(xmlPath);

    foreach (var text in texts)
    {
        if (!db.AvestanTexts.Any(t => t.Reference == text.Reference))
        {
            db.AvestanTexts.Add(text);
        }
    }

    await db.SaveChangesAsync();
    return Results.Ok(new { ImportedCount = texts.Count, Texts = texts });
});

app.MapGet("/api/texts", (AvestanDbContext db) =>
{
    return Results.Ok(db.AvestanTexts.ToList());
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
