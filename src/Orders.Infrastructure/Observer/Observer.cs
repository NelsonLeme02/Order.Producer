using System;
using Orders.Domain.Interface;

namespace Orders.Infrastructure.Observer;

public class Observer : IObserver
{
    public async Task<T> HandleAsync<T>(Func<Task<T>> action)
    {
        try
        {
            return await action();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("An error occurred while handling the action.", ex);
        }
    }
}
