using SM.Application.Interfaces;
using SM.Application.Interfaces.General;
using SM.Core.Entities;
using SM.Infra.Data;

namespace SM.Infra.Repositories.General;

public class UnitOfWork : IUnitOfWork
{
      readonly DatabaseContext context;
      public UnitOfWork(DatabaseContext databaseContext)
      {
            context = databaseContext;
            RefreshTokenRepository = new RefreshTokenRepository(context);
            Customers = new BaseSpecification<Customer>(context);
            Requests = new RequestRepository(context);
      }
      public IRefreshTokenRepository RefreshTokenRepository { get; }

      public IBaseSpecification<Customer> Customers { get; }

      public IRequestRepository Requests { get; }

      public void Dispose()
      {
            context.Dispose();
            GC.SuppressFinalize(this);
      }

      public async Task<int> SaveChangesAsync()
      {
            return await context.SaveChangesAsync();
      }
}
