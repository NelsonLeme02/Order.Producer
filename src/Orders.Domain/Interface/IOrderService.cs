using System;
using Orders.Domain.Entity;

namespace Orders.Domain.Interface;

public interface IOrderService
{
    Task CreateOrderAsync(Order order);
}
