using Employees.Api.ViewModels;

namespace Employees.Api.Abstraction
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeModel>> GetAllAsync();
        Task<EmployeeModel> GetByIdAsync(int id);
    }
}
