using AutoMapper;
using Employees.Api.Entity;
using Employees.Api.ViewModels;

namespace Employees.Api.Mapper
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<Employee, EmployeeModel>().ReverseMap();
        }
    }
}
