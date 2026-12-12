using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using Infrastructure;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Presentation;
using Presentation.MessageBroker;

var builder = WebApplication.CreateBuilder(args);


string connectionString = "User Id=postgres;Password=12345;Host=localhost;Port=5432;Database=postgres;";

builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddDbContext<TelemetryDbContext>(cnt => cnt.UseNpgsql(connectionString));

builder.Services.AddScoped<ISensorMeasurementRepository, SensorMeasurementRepository>();
builder.Services.AddScoped<ISensorMeasurementService, SensorMeasurementService>();

builder.Services.AddSingleton<MeasurementConsumer>();
builder.Services.AddHostedService<KafkaBackgroundService>();
var app = builder.Build();
app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
