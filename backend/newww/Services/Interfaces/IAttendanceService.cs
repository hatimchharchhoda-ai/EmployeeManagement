using newww.DTOs;

namespace newww.Services.Interfaces
{
    public interface IAttendanceService
    {
        Task<AttendanceDto> CreateAttendanceAsync(CreateAttendanceDto dto);
        Task<IEnumerable<AttendanceReportDto>> GetAttendanceReportByDateAsync(DateTime date);
        Task<AttendanceValidationDto> ValidatingData(int empId, double wHour);
    }
}
