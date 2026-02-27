using newww.DTOs;
using newww.Models;
using newww.Reposetory.Interfaces;
using newww.Services.Interfaces;

namespace newww.Services
{
    public class EmployeeService(IEmployeeRepo _repository) : IEmployeeService
    {
        public async Task<IEnumerable<EmployeeDetailsDto>> GetAllEmployeesDetailAsync()
        {
            var data = await _repository.GetAllEmployeesAsync();

            return data.Select(x => new EmployeeDetailsDto
            {
                Id = x.Id,
                PolicyId = x.PolicyId,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                IsActive = x.IsActive,
                AttendanceRecords = x.AttendanceRecords?.Select(e => new AttendanceDto
                {
                    AttendanceDate = e.AttendanceDate,
                    Status = e.Status,
                    HoursWorked = e.HoursWorked
                }).ToList()
            });
        }

        public async Task<EmployeeDetailsDto> GetEmployeeByIdAsync(int id)
        {
            var data = await _repository.GetOneEmployeeAsync(id);
            return new EmployeeDetailsDto
            {
                Id = data.Id,
                PolicyId = data.PolicyId,
                FirstName = data.FirstName,
                LastName = data.LastName,
                Email = data.Email,
                IsActive = data.IsActive,
                AttendanceRecords = data.AttendanceRecords?.Select(e => new AttendanceDto
                {
                    AttendanceDate = e.AttendanceDate,
                    Status = e.Status,
                    HoursWorked = e.HoursWorked
                }).ToList()
            };
        }

        public async Task<CreateEmployeeDto> CreateEmployeeAsync(CreateEmployeeDto dto)
        {
            if (await _repository.EmailExistsAsync(dto.Email))
                throw new ArgumentException("Email already exists");

            var entity = new Employee
            {
                PolicyId = dto.PolicyId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                IsActive = dto.IsActive
            };

            var created = await _repository.CreateAsync(entity);

            return new CreateEmployeeDto
            {
                PolicyId = created.PolicyId,
                FirstName = created.FirstName,
                LastName = created.LastName,
                Email = created.Email,
                IsActive = created.IsActive
            };
        }


    }
}
