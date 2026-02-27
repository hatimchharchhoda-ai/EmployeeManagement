using newww.DTOs;
using newww.Models;
using newww.Reposetory.Interfaces;
using newww.Services.Interfaces;

namespace newww.Services
{
    public class AttendanceService(IAttendanceRepo _repository, IPolicyService _policyService, IEmployeeService _employeeService) : IAttendanceService
    {
        public async Task<AttendanceDto> CreateAttendanceAsync(CreateAttendanceDto dto)
        {
            var entity = new AttendanceRecord
            {
                EmployeeId = dto.EmployeeId,
                AttendanceDate = dto.AttendanceDate,
                Status = dto.Status,
                HoursWorked = dto.HoursWorked
            };

            if (entity.Status == "Absent")
            {
                entity.HoursWorked = 0;
            }
            else
            {
                // here i need to call the employee service and get by id employee details
                var validation = await ValidatingData(entity.EmployeeId, entity.HoursWorked);
                entity.Status = validation.Status;
            }

            var created = await _repository.CreateAsync(entity);

            return new AttendanceDto
            {
                AttendanceDate = created.AttendanceDate,
                Status = created.Status,
                HoursWorked = created.HoursWorked
            };
        }

        public async Task<IEnumerable<AttendanceReportDto>> GetAttendanceReportByDateAsync(DateTime date)
        {
            var Attendancedata = await _repository.GetAttendanceByDateAsync(date);

            return Attendancedata.Select(x => new AttendanceReportDto
            {
                EmployeeId = x.EmployeeId,
                FullName = x.Employees.FirstName + " " + x.Employees.LastName,
                PolicyName = x.Employees.Policies.Name,
                MinDailyHours = x.Employees.Policies.MinDailyHours,
                AttendanceDate = x.AttendanceDate,
                Status = x.Status,
                HoursWorked = x.HoursWorked,
                DailyFlag = (x.Status == "ShortHours") ? "PolicyViolation" : "Ok"
            });
        }
        public async Task<AttendanceValidationDto> ValidatingData(int empId, double wHour)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(empId);
            var status = " ";

            if (employee == null)
                throw new Exception("Employee not found");

            var policy = await _policyService.GetPolicyByIdAsync(employee.PolicyId);

            if (policy == null)
                throw new Exception("Policy not found");

            if (wHour < policy.MinDailyHours)
                status = "ShortHours";
            else
                status = "Present";

            return new AttendanceValidationDto
            {
                Status = status
            };
        }
    }
}
