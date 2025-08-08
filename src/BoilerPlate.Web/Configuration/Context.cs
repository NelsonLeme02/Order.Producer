using System;
using BoilerPlate.Application.Repository;
using BoilerPlate.Domain.Interface;
using BoilerPlate.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace BoilerPlate.Web.Configuration;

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
