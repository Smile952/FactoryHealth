using Presentation.MessageBroker;

namespace Presentation;

public class KafkaBackgroundService(MeasurementConsumer consumer) : IHostedService
{
    Task task;
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        task = consumer.HandleMessagesAsync(cancellationToken);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if(task.Status == TaskStatus.Running)
            await Task.WhenAll(task);
        consumer.Dispose();
    }
}