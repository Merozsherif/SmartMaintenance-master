using Microsoft.EntityFrameworkCore;
using SM.Application.Interfaces;
using SM.Core.Entities;
using SM.Infra.Data;
using SM.Infra.Repositories.General;

namespace SM.Infra.Repositories;

public class RequestRepository(DatabaseContext ctx) : BaseSpecification<MaintenanceRequest>(ctx), IRequestRepository
{
      readonly DatabaseContext context = ctx;

      public async Task<MaintenanceRequest?> GetRequestWithDetailsAsync(int id)
      {
            return await context.Requests.Include(x => x.Customer).Include(x => x.AssignedTechnician).FirstOrDefaultAsync(x => x.Id == id);
      }
}
