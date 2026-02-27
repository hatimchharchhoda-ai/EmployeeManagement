using Microsoft.EntityFrameworkCore;
using newww.Data;
using newww.Models;
using newww.Reposetory.Interfaces;

namespace newww.Reposetory
{
    public class AttendanceRepo(AppDbContext _context) : IAttendanceRepo
    {
        public async Task<AttendanceRecord> CreateAsync(AttendanceRecord entity)
        {
            _context.AttendanceRecords.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<AttendanceRecord?>> GetAttendanceByDateAsync(DateTime date)
        {
            return await _context.AttendanceRecords
                .Where(p => p.AttendanceDate >= date && p.AttendanceDate <= date.AddDays(1))
                .Include(a => a.Employees)
                .ThenInclude(a => a.Policies)
                .ToListAsync();
        }
    }
}
