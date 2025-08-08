using System;

namespace Orders.Infrastructure.Context;

public class RabbitMQContext
{
    private readonly string amqpUrl = Environment.GetEnvironmentVariable("RabbitMQ")!;
}
