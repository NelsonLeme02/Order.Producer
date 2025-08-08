using System;
using Orders.Domain.Interface;
using Orders.Infrastructure.Context;

namespace Orders.Application.Repository;

public class GenericRepository<T>(ApplicationDbContext context) : IRepository<T> where T : class
{
    // Implementation of generic repository methods
    // Example: Add, Update, Delete, GetById, GetAll, etc.
}
