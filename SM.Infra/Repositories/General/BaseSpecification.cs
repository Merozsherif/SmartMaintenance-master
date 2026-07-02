using Microsoft.EntityFrameworkCore;
using SM.Application.Interfaces.General;
using SM.Application.Specifications;
using SM.Infra.Data;

namespace SM.Infra.Repositories.General;

public class BaseSpecification<T>(DatabaseContext ctx) : Repository<T>(ctx), IBaseSpecification<T> where T : class
{
      readonly DatabaseContext context = ctx;

      public async Task<IEnumerable<T>> GetBySpecificationsAsync(Specification<T> specific)
      {
            return await ApplySpecification(specific).ToListAsync();
      }

      public async Task<int> GetCountBySpecificationsAsync(Specification<T> specific)
      {
            return await ApplySpecification(specific).CountAsync();
      }

      IQueryable<T> ApplySpecification(Specification<T> specific)
      {
            return SpecificationEvaluator<T>.GetQuery(context.Set<T>().AsQueryable(), specific);
      }
}

public class SpecificationEvaluator<T> where T : class
{
      public static IQueryable<T> GetQuery(IQueryable<T> input, Specification<T> spec)
      {
            var query = input;
            if (spec.Criteria != null)
                  query = query.Where(spec.Criteria);
            if (spec.Includes != null)
                  query = spec.Includes.Aggregate(query, (current, include) => current.Include(include));
            if (spec.IsPagingEnabled)
                  query = query.Skip(spec.Skip).Take(spec.Take);

            return query;
      }
}
