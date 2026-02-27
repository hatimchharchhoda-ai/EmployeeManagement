using newww.DTOs;
using newww.Models;

namespace newww.Reposetory.Interfaces
{
    public interface IAttendanceRepo
    {
        Task<AttendanceRecord> CreateAsync(AttendanceRecord entity);
        Task<IEnumerable<AttendanceRecord?>> GetAttendanceByDateAsync(DateTime date);
    }
}
