using System;
using Microsoft.EntityFrameworkCore;
using SM.Application.Interfaces.General;
using SM.Infra.Data;

namespace SM.Infra.Repositories.General;

public class Repository<T>(DatabaseContext ctx) : IRepository<T> where T : class
{
      readonly DatabaseContext context = ctx;
      DbSet<T> Set() => context.Set<T>();

      public async Task<T?> FindAsync(int id)
      {
            return await Set().FindAsync(id);
      }

      public async Task AddAsync(T entity)
      {
            await Set().AddAsync(entity);
      }

}
