using AutoMapper;
using Emp.Module.DataModel;
using Emp.Module.ViewModel;
using Emp.Repository.IRepository;
using Emp.Services.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Emp.Module.Enum.StatusEnum;

namespace Emp.Services.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;
        public DepartmentService(IDepartmentRepository departmentRepository, IMapper mapper)
        {
            _departmentRepository = departmentRepository;
            _mapper = mapper;
        }
        public async Task<ApiResponse> GetDepartments()
        {
            ApiResponse response = new ApiResponse();

            try
            {
                List<TblDepartment> data = await _departmentRepository.GetDepartments();

                if(data == null)
                {
                    response.StatusCode = 404;
                    response.Message = "No data";
                    response.Data = null;
                    return response;
                }

                response.StatusCode = 200;
                response.Message = StatusCode.Success.ToString();

                response.Data = _mapper.Map<List<GetDepartmentDto>>(data);
                return response;
            }
            catch(Exception ex) 
            {
                response.StatusCode = 500;
                response.Message = ex.Message;
                response.Data = null;
                return response;
            }
        }
    }
}
