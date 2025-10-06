using CsvHelper.Configuration;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SensorsDataPOC.Application.DTOs;
using SensorsDataPOC.Application.Interfaces;
using SensorsDataPOC.Infrastructure.Messaging;
using System.Globalization;

namespace SensorsDataPOC.Infrastructure.External.CsvReader
{
    public class CsvDataIngestionService : BackgroundService
    {
        private readonly ISensorApplicationService _sensorService;
        private readonly IHubContext<SensorHub> _hubContext;
        private readonly ILogger<CsvDataIngestionService> _logger;

        public CsvDataIngestionService(
            ISensorApplicationService sensorService,
            IHubContext<SensorHub> hubContext,
            ILogger<CsvDataIngestionService> logger)
        {
            _sensorService = sensorService;
            _hubContext = hubContext;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                using var reader = new StreamReader("Data/sensors.csv");
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HeaderValidated = null,
                    MissingFieldFound = null,
                    PrepareHeaderForMatch = args => args.Header.ToLower(),
                };

                using var csv = new CsvHelper.CsvReader(reader, config);
                var records = csv.GetRecords<SensorReadingDto>().ToList();

                _logger.LogInformation($"Loaded {records.Count} records from CSV.");

                int index = 0;
                while (!stoppingToken.IsCancellationRequested)
                {
                    var batch = records.Skip(index).Take(1000).ToList();
                    if (!batch.Any())
                    {
                        index = 0;
                        continue;
                    }

                    foreach (var record in batch)
                    {
                        await _sensorService.ProcessSensorDataAsync(
                            record.SensorId,
                            record.SensorType,
                            record.Timestamp,
                            record.Value
                        );
                    }

                    await _hubContext.Clients.All.SendAsync("ReceiveBatch", batch);

                    var stats = await _sensorService.GetStatsAsync();
                    await _hubContext.Clients.All.SendAsync("ReceiveStats", stats);

                    index += 1000;
                    await Task.Delay(1000, stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CSV Data Ingestion Service");
            }
        }
    }
}
