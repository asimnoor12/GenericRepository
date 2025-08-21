using GenericRepository.Data;
using GenericRepository.Models;
using GenericRepository.Repositories.GenericRepo;
using Microsoft.EntityFrameworkCore;

namespace GenericRepository.Repositories.EmployeeRepo
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        // Non-generic
        public async Task<IEnumerable<Employee>> GetEmployeesWithHighSalaryAsync(decimal minSalary)
        {
            return await _context.Employees
                .Where(e => e.Salary >= minSalary)
                .ToListAsync();
        }
    }

}
