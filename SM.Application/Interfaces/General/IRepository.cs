using System;

namespace SM.Application.Interfaces.General;

public interface IRepository<T> where T : class
{
      Task<T?> FindAsync(int id);
      Task AddAsync(T entity);
}
