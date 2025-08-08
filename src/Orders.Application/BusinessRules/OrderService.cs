using System;
using Orders.Domain.Entity;
using Orders.Domain.Interface;

namespace Orders.Application.BusinessRules;

public class OrderService : IOrderService
{
    public Task CreateOrderAsync(Order order)
    {
        throw new NotImplementedException();
    }
}
