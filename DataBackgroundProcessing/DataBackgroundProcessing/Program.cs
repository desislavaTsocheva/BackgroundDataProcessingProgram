using DataBackgroundProcessing.Data;
using DataBackgroundProcessing.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Runtime.InteropServices.Marshalling;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=demographics.db"));

builder.Services.AddHostedService<DataBackgroundProcessing.Services.DemographicsWorker>();
builder.Services.AddHealthChecks();
builder.Services.AddMemoryCache();

var app = builder.Build();

app.MapGet("/api/demographics", async (AppDbContext db, IMemoryCache cache, string? state) =>
{
    string cacheKey = "demographics_data";

    if (!cache.TryGetValue(cacheKey, out List<StateStatistics>? results))
    {
        results = await db.StateStatistics.ToListAsync();

        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));

        cache.Set(cacheKey, results, cacheOptions);
    }

    if (!string.IsNullOrEmpty(state))
    {
        var filtered = results?.Where(s => s.StateName.ToLower() == state.ToLower()).ToList();
        return filtered?.Any() == true ? Results.Ok(filtered) : Results.NotFound("Няма данни.");
    }

    return Results.Ok(results);
});


app.MapGet("/test_data", async () =>
{
    using var client = new HttpClient();
    string url = @"";
    try
    {
        var response = await client.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            var data = await response.Content.ReadFromJsonAsync<DataBackgroundProcessing.Models.Response>();
            var result = data.features
            .GroupBy(f => f.attributes.STATE_NAME)
            .Select(g => new StateStatistics
         {
             StateName = g.Key,
             Population = g.Sum(f => f.attributes.POPULATION ?? 0),
             LastUpdated = DateTime.Now
         }).ToList();
            return Results.Ok(result);
        }
        return Results.Problem("Грешка");
    }
    catch (Exception e)
    {
        return Results.Problem(detail: e.StackTrace, title: e.Message);
    }
});

app.MapHealthChecks("/health");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
