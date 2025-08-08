using System;
using BoilerPlate.Infrastructure.Context;

namespace BoilerPlate.Adapters.Outbound.Producer;

public class Producer<T>(string queue) : RabbitMQContext
{
    public async Task PublishAsync(T message)
    {
        // Implementation for publishing the message to the RabbitMQ queue
        // This is a placeholder; actual implementation will depend on RabbitMQ client library used
        Console.WriteLine($"Publishing message to queue {queue}: {message}");
        await Task.CompletedTask; // Simulate async operation
    }
}