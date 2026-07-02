using AutoMapper;
using SM.Application.DTOs.Customers;
using SM.Application.DTOs.Requests;
using SM.Core.Entities;

namespace SM.Infra.Mapping;

public class MappingProfile : Profile
{
      public MappingProfile()
      {
            //Customer Mapping
            CreateMap<CustomerRequest, Customer>(); //create, update
            CreateMap<QuickCreateRequest, Customer>();//create quick
            CreateMap<Customer, CustomerResponse>();

            //Maintenance Request Mapping
            CreateMap<MaintenanceReqRequest, MaintenanceRequest>(); 
            CreateMap<MaintenanceRequest, MaintenanceResponse>();
            CreateMap<Customer, CustomerSimple>();
            CreateMap<User, TechnicianSimple>();
      }
}
