using AutoMapper;
using Employees.Api.ViewModels;
using Employees.Api.Abstraction;
using Employees.Api.Repository;

namespace Employees.Api.Service
{
    public class EmployeeService : IEmployeeService
    {
        private readonly UnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public EmployeeService(IMapper mapper, UnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<EmployeeModel>> GetAllAsync()
        {
            return _mapper.Map<List<EmployeeModel>>(await _unitOfWork.EmployeeRepository.GetAsync(filter: (c => !c.IsDeleted), (c => c.OrderBy(a => a.Id))));
        }

        public async Task<EmployeeModel> GetByIdAsync(int id)
        {
            var Result = await _unitOfWork.EmployeeRepository.GetAsync(filter: (c => c.Id == id));
            var employee = Result.FirstOrDefault();
            return _mapper.Map<EmployeeModel>(employee);
        }
    }
}
