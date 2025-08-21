using GenericRepository.Models;
using GenericRepository.Repositories.EmployeeRepo;
using GenericRepository.Repositories.GenericRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GenericRepository.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IGenericRepository<Employee> _repo;
        private readonly IEmployeeRepository _employeeRepository;


        public EmployeesController(IGenericRepository<Employee> repo, IEmployeeRepository employeeRepository)
        {
            _repo = repo;
            _employeeRepository = employeeRepository;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllEmplpoyees()
        {
            var employees = await _repo.GetAllAsync();
            return Ok(employees);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _repo.GetByIdAsync(id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }


        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] Employee employee)
        {
            await _repo.AddAsync(employee);
            await _repo.SaveAsync();
            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (id != employee.Id) return BadRequest("Mismatched id");
            _repo.Update(employee);
            await _repo.SaveAsync();
            return NoContent();
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _repo.GetByIdAsync(id);
            if (employee == null) return NotFound();
            _repo.Delete(employee);
            await _repo.SaveAsync();
            return NoContent();
        }


        // ---------- Non-Generic ----------
        [HttpGet("{minSalary:decimal}")]
        public async Task<IActionResult> GetHighSalaryEmployees(decimal minSalary)
        {
            var employees = await _employeeRepository.GetEmployeesWithHighSalaryAsync(minSalary);
            return Ok(employees);
        }
    }
}
