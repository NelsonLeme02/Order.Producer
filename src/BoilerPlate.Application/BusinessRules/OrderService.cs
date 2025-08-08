using System;
using BoilerPlate.Domain.Entity;
using BoilerPlate.Domain.Interface;

namespace BoilerPlate.Application.BusinessRules;

public class OrderService : IOrderService
{
    public Task CreateOrderAsync(Order order)
    {
        throw new NotImplementedException();
    }
}
