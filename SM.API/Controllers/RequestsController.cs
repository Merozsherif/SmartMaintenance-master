using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SM.Application.DTOs.Common;
using SM.Application.DTOs.Requests;
using SM.Application.Interfaces.General;
using SM.Application.Specifications;
using SM.Application.Validators.Requests;
using SM.Core.Entities;
using SM.Core.Enums;

namespace SM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestsController(IUnitOfWork unitOfWork, IMapper map, UserManager<User> userManager) : ControllerBase
    {
        readonly IUnitOfWork unit = unitOfWork;
        readonly IMapper mapper = map;
        readonly UserManager<User> userMng = userManager;

        //get by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRequestsById(int id)
        {
            var request = await unit.Requests.FindAsync(id);
            if (request == null) return NotFound(new { message = "Maintenance request not found." });
            var createdReq = await unit.Requests.GetRequestWithDetailsAsync(request?.Id ?? 0);
            if (createdReq == null) return BadRequest(new { message = "Failed to create maintenance request." });
            var dto = mapper.Map<MaintenanceResponse>(createdReq);
            return Ok(dto);
        }

        //get all with filter, pagination
        [HttpGet]
        public async Task<IActionResult> GetRequests([FromQuery] MaintenanceFilterRequest filter)
        {

            var spec = new RequestSpecification(filter);
            spec.AddInclude(r => r.Customer);
            spec.AddInclude(r => r.AssignedTechnician!);
            var specCount = new RequestSpecification(filter, true);

            var requests = await unit.Requests.GetBySpecificationsAsync(spec);
            if (requests == null || !requests.Any())
            {
                return Ok(new PagginationResponse<MaintenanceResponse>
                {
                    Data = [],
                    TotalCount = 0,
                    PageNumber = filter.PageNumber,
                    PageSize = filter.PageSize
                });
            }
            var totalCount = await unit.Requests.GetCountBySpecificationsAsync(specCount);
            var dto = mapper.Map<IEnumerable<MaintenanceResponse>>(requests);
            var res = new PagginationResponse<MaintenanceResponse>
            {
                Data = dto,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
            };

            return Ok(res);
        }

        //create
        [HttpPost("create")]
        public async Task<IActionResult> CreateRequest(MaintenanceReqRequest req)
        {
            if (req.AssignedTechnicianId != null || req.AssignedTechnicianId != 0)
            {
                var isValid = await new MaintenanceReqRequestAsyncValidator(userMng).ValidatePreferredTechnicianAsync(req.AssignedTechnicianId);
                if (!isValid) return BadRequest(new { message = "The technician id you entered is not a technician." });
            }
            var request = mapper.Map<MaintenanceRequest>(req);
            if (request != null)
            {
                request.CreatedAt = DateTime.UtcNow;
                request.RequestNumber = GenerateRequestNumber();
                request.Status = RequestStatus.Pending;
                if(request.AssignedTechnicianId!=null && request.ScheduledDate.HasValue) request.Status = RequestStatus.Assigned;
                await unit.Requests.AddAsync(request);
                await unit.SaveChangesAsync();
            }
            var createdReq = await unit.Requests.GetRequestWithDetailsAsync(request?.Id ?? 0);
            if (createdReq == null) return BadRequest(new { message = "Failed to create maintenance request." });
            var dto = mapper.Map<MaintenanceResponse>(createdReq);
            return Ok(dto);
        }

        private static string GenerateRequestNumber() //TODO: with Ai
        {
            return $"REQ-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}".Substring(0, 15);
        }

        //edit (تعيين فني)
        [HttpPut("{id}/assign")]
        public async Task<IActionResult> AssignTechToRequest(int id, [FromBody] UpdateAssignTechnician model)
        {

            var request = await unit.Requests.FindAsync(id);
            if (request == null) return NotFound(new { message = "Maintenance request not found." });
            if (request.Status == RequestStatus.Completed)
                return BadRequest("Cannot modify a completed request.");
            if (request.AssignedTechnicianId != null) request.AssignedTechnicianId = model.AssignedTechnicianId;
            if (model.ScheduledDate.HasValue) request.ScheduledDate = model.ScheduledDate;
            request.Status = RequestStatus.Assigned;
            await unit.SaveChangesAsync();
            return Ok(new { message = "Technician assigned successfully." });
        }

        //edit (تغيير الحالة)
        [HttpPut("{id}/{status}")]
        public async Task<IActionResult> ChangeStatusOfRequest(int id, RequestStatus status)
        {
            var request = await unit.Requests.FindAsync(id);
            if (request == null) return NotFound(new { message = "Maintenance request not found." });
            if (request.Status == RequestStatus.Completed)
                return BadRequest("Cannot modify a completed request.");
            request.Status = status;
            /*             if (status == RequestStatus.InProgress)
                            request.StartedAt = DateTime.UtcNow;

                        if (model.Status == RequestStatus.Completed)
                        {
                            request.CompletedAt = DateTime.UtcNow;
                        } */
            await unit.SaveChangesAsync();
            return Ok(new { message = "Request status updated successfully." });
        }

    }

}
