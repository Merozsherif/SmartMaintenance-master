using SM.Application.Interfaces.General;
using SM.Core.Entities;

namespace SM.Application.Interfaces;

public interface IRequestRepository : IBaseSpecification<MaintenanceRequest>
{
      Task<MaintenanceRequest?> GetRequestWithDetailsAsync(int id);
}