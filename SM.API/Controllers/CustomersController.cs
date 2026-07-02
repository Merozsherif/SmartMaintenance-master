using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SM.Application.DTOs.Common;
using SM.Application.DTOs.Customers;
using SM.Application.Interfaces.General;
using SM.Application.Specifications;
using SM.Core.Entities;

namespace SM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController(IUnitOfWork unitofwork, IMapper map) : ControllerBase
    {
        readonly IUnitOfWork unit = unitofwork;
        readonly IMapper mapper = map;

        [HttpPost("create")]
        public async Task<IActionResult> Create(CustomerRequest request)
        {
            var customer = mapper.Map<Customer>(request);
            if (customer != null)
            {
                customer.CreatedAt = DateTime.UtcNow;
                await unit.Customers.AddAsync(customer);
                await unit.SaveChangesAsync();
            }
            var dto = mapper.Map<CustomerResponse>(customer);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        [HttpPost("quick/create")]
        public async Task<IActionResult> QuickCreate(QuickCreateRequest request)
        {
            var customer = mapper.Map<Customer>(request);
            if (customer != null)
            {
                customer.CreatedAt = DateTime.UtcNow;
                await unit.Customers.AddAsync(customer);
                await unit.SaveChangesAsync();
            }
            var dto = mapper.Map<CustomerResponse>(customer);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await unit.Customers.FindAsync(id);
            if (customer == null) return NotFound(new { message = "Customer not found." });
            var dto = mapper.Map<CustomerResponse>(customer);
            return Ok(dto);
        }

        [HttpGet] //with filters, pagging
        public async Task<IActionResult> GetAll([FromQuery] CustomerFilterRequest filter)
        {
            var spec = new CustomerSpecifications(filter);
            var countSpec = new CustomerSpecifications(filter, true);
            var customers = await unit.Customers.GetBySpecificationsAsync(spec);
            if (customers == null) Ok(new { message = "There are no customers currently." });
            var totalCount = await unit.Customers.GetCountBySpecificationsAsync(countSpec);
            var dto = mapper.Map<IEnumerable<CustomerResponse>>(customers);
            var res = new PagginationResponse<CustomerResponse>
            {
                Data = dto,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
            };
            return Ok(res);
        }

        [HttpPut("edit/{id}")] //with filters, pagging
        public async Task<IActionResult> Update(int id, CustomerRequest request)
        {
            var customer = await unit.Customers.FindAsync(id);
            if (customer == null) return NotFound(new { message = "Customer not found." });
            mapper.Map(request, customer);
            customer.UpdatedAt = DateTime.UtcNow;
            await unit.SaveChangesAsync();
            var dto = mapper.Map<CustomerResponse>(customer);
            return Ok(dto);
        }
    }
}
