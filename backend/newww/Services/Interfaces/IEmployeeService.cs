using newww.DTOs;

namespace newww.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDetailsDto>> GetAllEmployeesDetailAsync();
        Task<EmployeeDetailsDto> GetEmployeeByIdAsync(int id);
        Task<CreateEmployeeDto> CreateEmployeeAsync(CreateEmployeeDto dto);
    }
}
