using DataBackgroundProcessing.Data;
using DataBackgroundProcessing.Models;

namespace DataBackgroundProcessing.Services
{
    public class DemographicsWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DemographicsWorker> _logger;

        public DemographicsWorker(IServiceProvider serviceProvider, ILogger<DemographicsWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Фоновият процес започна извличане на данни в: {time}", DateTimeOffset.Now);

                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                        await UpdateDemographics(dbContext);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Грешка във фоновия процес.");
                }

                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }

        private async Task UpdateDemographics(AppDbContext dbContext)
        {
            using var client = new HttpClient();
            string url = "";

            var httpResponse = await client.GetAsync(url);

            if (httpResponse.IsSuccessStatusCode)
            {
                var data = await httpResponse.Content.ReadFromJsonAsync<Response>();

                if (data?.features != null)
                {
                    var stats = data.features
                        .GroupBy(f => f.attributes.STATE_NAME)
                        .Select(g => new StateStatistics
                        {
                            StateName = g.Key,
                            Population = g.Sum(f => f.attributes.POPULATION ?? 0),
                            LastUpdated = DateTime.Now
                        }).ToList();

                    dbContext.StateStatistics.RemoveRange(dbContext.StateStatistics);
                    int count = stats.Count();
                    await dbContext.StateStatistics.AddRangeAsync(stats);
                    await dbContext.SaveChangesAsync();

                    _logger.LogInformation($"Успешно обработени и записани {count} щата.", stats.Count);
                }
            }
            else
            {
                _logger.LogError("Неуспешна заявка към Esri. Статус код: {code}", httpResponse.StatusCode);
            }
        }
    }
}