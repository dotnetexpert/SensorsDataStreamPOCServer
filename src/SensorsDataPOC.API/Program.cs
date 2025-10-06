using SensorsDataPOC.Application.Interfaces;
using SensorsDataPOC.Domain.Services;
using SensorsDataPOC.Infrastructure.Data.Repositories;
using SensorsDataPOC.Infrastructure.External.CsvReader;
using SensorsDataPOC.Infrastructure.Messaging;
using SensorsDataPOC.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddSignalR();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(SensorsDataPOC.Application.UseCases.ProcessSensorData.ProcessSensorDataHandler).Assembly));

builder.Services.AddSingleton<ISensorRepository, SensorRepository>();
builder.Services.AddSingleton<IAlertRuleService, AlertRuleService>();
builder.Services.AddSingleton<IStatsCalculationService, StatsCalculationService>();
builder.Services.AddSingleton<IEventBus, EventBus>();
builder.Services.AddSingleton<ISensorApplicationService, SensorApplicationService>();
builder.Services.AddHostedService<CsvDataIngestionService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHub<SensorHub>("/sensorHub");

app.Run();
