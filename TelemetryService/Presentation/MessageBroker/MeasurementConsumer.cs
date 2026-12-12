using System.Text.Json;
using Application.DTOs;
using Application.Interfaces.Services;
using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;

namespace Presentation.MessageBroker;

public class MeasurementConsumer(IServiceScopeFactory scopeFactory) : IDisposable
{
    private readonly IConsumer<Ignore, string> consumer =
        new ConsumerBuilder<Ignore, string>(new ConsumerConfig
        {
            BootstrapServers = "localhost:9092",
            GroupId = "foo",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false
        }).Build();
    
    public Task HandleMessagesAsync(CancellationToken ct)
    {
        Func<Task> action = async () => {
            consumer.Subscribe("topic");
            try
            {
                while(!ct.IsCancellationRequested){
                
                    var message = consumer.Consume();
                    var measurement = JsonSerializer.Deserialize<CreateSensorMeasurement>(message.Message.Value) 
                        ?? throw new JsonException("Measurement is null");
                    await SaveWithRetryAsync(measurement, ct);
                    consumer.Commit(message);
                }    
            }catch(OperationCanceledException) when (ct.IsCancellationRequested)
            {
                
            }
            finally
            {
                consumer.Close();
            }
            
        };
        return Task.Run(action);
    }
    private async Task SaveWithRetryAsync(CreateSensorMeasurement createSensorMeasurement, CancellationToken ct)
    {
        while (true)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var sensorMeasurementService = scope.ServiceProvider.GetRequiredService<ISensorMeasurementService>();
                await sensorMeasurementService.CreateMeasurementAsync(createSensorMeasurement);
                return;
            }catch(DbUpdateException)
            {
                await Task.Delay(TimeSpan.FromSeconds(2), ct);
            }
        }
    }
    public void Dispose()
    {
        consumer.Dispose();
    }
}