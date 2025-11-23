using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Emp.Module.DataModel;
using Emp.Module.ViewModel;

namespace Emp.Module
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<TblEmployee, GetEmployeeDto>().ReverseMap();
            CreateMap<TblEmployee, LoginEmployeeDto>().ReverseMap();
            CreateMap<TblEmployee, UpdateDto>().ReverseMap();
            CreateMap<TblDepartment, GetDepartmentDto>().ReverseMap();
        }
    }
}
