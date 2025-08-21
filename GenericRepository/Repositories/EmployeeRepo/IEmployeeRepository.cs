using GenericRepository.Models;
using GenericRepository.Repositories.GenericRepo;

namespace GenericRepository.Repositories.EmployeeRepo
{
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        Task<IEnumerable<Employee>> GetEmployeesWithHighSalaryAsync(decimal minSalary);
    }
}
