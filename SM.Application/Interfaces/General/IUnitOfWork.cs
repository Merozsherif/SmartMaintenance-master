using SM.Core.Entities;

namespace SM.Application.Interfaces.General;

public interface IUnitOfWork : IDisposable
{
      IRefreshTokenRepository RefreshTokenRepository { get; }
      IBaseSpecification<Customer> Customers { get; }
      IRequestRepository Requests { get; }

      Task<int> SaveChangesAsync();
}
