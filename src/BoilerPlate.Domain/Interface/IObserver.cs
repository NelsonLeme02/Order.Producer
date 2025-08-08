using System;

namespace BoilerPlate.Domain.Interface;

public interface IObserver
{
    Task<T> HandleAsync<T>(Func<Task<T>> action);
}
