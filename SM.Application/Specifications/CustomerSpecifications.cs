using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SM.Application.DTOs.Customers;
using SM.Application.Extensions;
using SM.Application.Interfaces;
using SM.Core.Entities;

namespace SM.Application.Specifications;

public class CustomerSpecifications : Specification<Customer>
{
      public CustomerSpecifications(CustomerFilterRequest filter, bool forCount = false)
      {
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                  Expression<Func<Customer, bool>> exp = c => c.FullName.Contains(filter.Search) || c.Email.Contains(filter.Search) || (c.PhoneNumber ?? "").Contains(filter.Search);
                  Criteria = Criteria == null ? exp : Criteria.And(exp);
            }
            if (!string.IsNullOrWhiteSpace(filter.City))
            {
                  Expression<Func<Customer, bool>> exp = c => c.City == filter.City;

                  Criteria = Criteria == null ? exp : Criteria.And(exp);
            }

            if (filter.Type.HasValue)
            {
                  Expression<Func<Customer, bool>> exp = c => c.Type == filter.Type;
                  Criteria = Criteria == null ? exp : Criteria.And(exp);
            }
            if (filter.CreatedFrom.HasValue)
            {
                  Expression<Func<Customer, bool>> exp = c => c.CreatedAt >= filter.CreatedFrom.Value;
                  Criteria = Criteria == null ? exp : Criteria.And(exp);
            }
            if (filter.CreatedTo.HasValue)
            {
                  var endDate = filter.CreatedTo.Value.Date.AddDays(1).AddTicks(-1);
                  Expression<Func<Customer, bool>> exp = c => c.CreatedAt <= endDate;
                  Criteria = Criteria == null ? exp : Criteria.And(exp);
            }
            if (!forCount) if (filter.PageNumber > 0 && filter.PageSize > 0)
            {
                  var skip = (filter.PageNumber - 1) * filter.PageSize;
                  ApplyPaging(filter.PageSize, skip);
            }
      }

}
