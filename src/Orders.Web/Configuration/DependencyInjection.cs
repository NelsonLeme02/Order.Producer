using System;
using Orders.Application.BusinessRules;
using Orders.Domain.Entity;
using Orders.Domain.Interface;
using Orders.Infrastructure.Observer;

namespace Orders.Web.Configuration;

public static class DependencyInjection
{
    public static void AddDependencyInjection(this IServiceCollection services)
    {
        services.AddSingleton<IObserver, Observer>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddRepository<Order>();
    }
}
