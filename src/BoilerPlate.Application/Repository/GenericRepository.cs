using System;
using BoilerPlate.Domain.Interface;
using BoilerPlate.Infrastructure.Context;

namespace BoilerPlate.Application.Repository;

public class GenericRepository<T>(ApplicationDbContext context) : IRepository<T> where T : class
{
    // Implementation of generic repository methods
    // Example: Add, Update, Delete, GetById, GetAll, etc.
}
