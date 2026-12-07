using Employees.Api.Abstraction;
using Employees.Api.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Employees.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseModel<List<EmployeeModel>>>> GetAll()
        {
            try
            {
                var employees = (await _employeeService.GetAllAsync()).ToList();

                return Ok(new ResponseModel<List<EmployeeModel>>
                {
                    Success = true,
                    Result = employees
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ResponseModel<List<EmployeeModel>>
                    {
                        Success = false,
                        Message = "An unexpected error occurred.",
                        Error = ex.Message
                    });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResponseModel<EmployeeModel>>> GetById(int id)
        {
            try
            {
                var employee = await _employeeService.GetByIdAsync(id);

                if (employee == null)
                {
                    return NotFound(new ResponseModel<EmployeeModel>
                    {
                        Success = false,
                        Message = "Employee not found."
                    });
                }

                return Ok(new ResponseModel<EmployeeModel>
                {
                    Success = true,
                    Result = employee
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ResponseModel<EmployeeModel>
                    {
                        Success = false,
                        Message = "An unexpected error occurred.",
                        Error = ex.Message
                    });
            }
        }
    }
}
