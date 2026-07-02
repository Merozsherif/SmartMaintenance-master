using SM.Application.Specifications;

namespace SM.Application.Interfaces.General;

public interface IBaseSpecification<T> : IRepository<T> where T : class
{
      Task<IEnumerable<T>> GetBySpecificationsAsync(Specification<T> specific);
      Task<int> GetCountBySpecificationsAsync(Specification<T> specific);
}
