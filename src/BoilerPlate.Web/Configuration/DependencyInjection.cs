using System;
using BoilerPlate.Application.BusinessRules;
using BoilerPlate.Domain.Entity;
using BoilerPlate.Domain.Interface;
using BoilerPlate.Infrastructure.Observer;

namespace BoilerPlate.Web.Configuration;

public static class DependencyInjection
{
    public static void AddDependencyInjection(this IServiceCollection services)
    {
        services.AddSingleton<IObserver, Observer>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddRepository<Order>();
    }
}
