using newww.Models;

namespace newww.Reposetory.Interfaces
{
    public interface IEmployeeRepo
    {
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        Task<Employee> GetOneEmployeeAsync(int id);
        Task<Employee> CreateAsync(Employee entity);
        Task<bool> EmailExistsAsync(string? email);
    }
}
