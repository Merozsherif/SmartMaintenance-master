using System.Linq.Expressions;

namespace SM.Application.Specifications;

public class Specification<T> where T : class
{
      public Expression<Func<T, bool>>? Criteria { get; set; }

      public List<Expression<Func<T, object>>> Includes { get; } = [];

      public int Take { get; private set; }

      public int Skip { get; private set; }

      public bool IsPagingEnabled { get; private set; }

      public void AddInclude(Expression<Func<T, object>> expression)
      {
            Includes.Add(expression);
      }

      public void ApplyPaging(int take, int skip)
      {
            Take = take;
            Skip = skip;
            IsPagingEnabled = true;
      }
}
