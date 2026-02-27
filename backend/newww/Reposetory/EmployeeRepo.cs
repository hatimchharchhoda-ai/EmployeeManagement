using Microsoft.EntityFrameworkCore;
using newww.Data;
using newww.Models;
using newww.Reposetory.Interfaces;

namespace newww.Reposetory
{
    public class EmployeeRepo(AppDbContext _context) : IEmployeeRepo
    {
        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
            => await _context.Employees
                .Include(p => p.AttendanceRecords)
                .ToListAsync();

        public async Task<Employee> GetOneEmployeeAsync(int id)
            => await _context.Employees
                .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<Employee> CreateAsync(Employee entity)
        {
            _context.Employees.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> EmailExistsAsync(string? email)
        {
            if (string.IsNullOrEmpty(email)) return false;

            return await _context.Employees
                .AnyAsync(x => x.Email == email );
        }
    }
}
