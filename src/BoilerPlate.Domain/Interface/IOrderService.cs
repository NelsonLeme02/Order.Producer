using System;
using BoilerPlate.Domain.Entity;

namespace BoilerPlate.Domain.Interface;

public interface IOrderService
{
    Task CreateOrderAsync(Order order);
}
