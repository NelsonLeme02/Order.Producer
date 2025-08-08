using System;

namespace BoilerPlate.Infrastructure.Context;

public class RabbitMQContext
{
    private readonly string amqpUrl = Environment.GetEnvironmentVariable("RabbitMQ")!;
}
