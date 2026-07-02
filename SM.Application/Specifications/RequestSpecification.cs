using System.Linq.Expressions;
using SM.Application.Extensions;
using SM.Core.Entities;

namespace SM.Application.Specifications;

public class RequestSpecification : Specification<MaintenanceRequest>
{
      public RequestSpecification(DTOs.Requests.MaintenanceFilterRequest filter, bool forCount = false)
      {
            if (!string.IsNullOrWhiteSpace(filter.Search))
                  AssignCriteria(r => r.Title.Contains(filter.Search) ||
                        r.Description.Contains(filter.Search) ||
                        r.RequestNumber.Contains(filter.Search));

            if (filter.Priority.HasValue) AssignCriteria(r => r.Priority == filter.Priority);

            if (filter.Status.HasValue) AssignCriteria(r => r.Status == filter.Status);




            if (filter.CreatedFrom.HasValue) AssignCriteria(r => r.CreatedAt >= filter.CreatedFrom.Value);

            if (filter.CreatedTo.HasValue)
            {
                  var endDate = filter.CreatedTo.Value.Date.AddDays(1).AddTicks(-1);
                  Expression<Func<MaintenanceRequest, bool>> exp = c => c.CreatedAt <= endDate;
                  Criteria = Criteria == null ? exp : Criteria.And(exp);
            }

            if (filter.ScheduledDate.HasValue) AssignCriteria(r => r.ScheduledDate == filter.ScheduledDate.Value);

            if (filter.CustomerId != null) AssignCriteria(r => r.CustomerId == filter.CustomerId);

            if (filter.TechnicianId != null) AssignCriteria(r => r.AssignedTechnicianId == filter.TechnicianId);

            //pagination
            if (!forCount)
                  if (filter.PageNumber > 0 && filter.PageSize > 0)
                  {
                        var skip = (filter.PageNumber - 1) * filter.PageSize;
                        ApplyPaging(filter.PageSize, skip);
                  }
      }

      void AssignCriteria(Expression<Func<MaintenanceRequest, bool>> exp)
      {
            Criteria = Criteria == null ? exp : Criteria.And(exp);
      }
}
