using System;
using Orders.Application.Repository;
using Orders.Domain.Interface;
using Orders.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Orders.Web.Configuration;

public static class Context
{
    public static void AddContexts(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString;
        string amqpUrl;

#if DEBUG
        connectionString = Environment.GetEnvironmentVariable("DefaultConnection")!;
#endif
#if !DEBUG
        connectionString = configuration.GetConnectionString("DefaultConnection")!;
#endif

        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
        services.AddSingleton<RabbitMQContext>();
    }
    public static void AddRepository<T>(this IServiceCollection services) where T : class
    {
        services.AddScoped<IRepository<T>, GenericRepository<T>>();
    }
}
