using Microsoft.EntityFrameworkCore;
using newww.Models;
using System.ComponentModel.DataAnnotations;

namespace newww.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<AttendanceRecord> AttendanceRecords {  get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Policie> Policies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>()
                .HasOne(h => h.Policies)
                .WithMany(p => p.Employees)
                .HasForeignKey(h => h.PolicyId);

            modelBuilder.Entity<AttendanceRecord>()
                .HasOne(e => e.Employees)
                .WithMany(p => p.AttendanceRecords)
                .HasForeignKey(e => e.EmployeeId);

            modelBuilder.Entity<AttendanceRecord>()
                .HasIndex(a => new { a.EmployeeId, a.AttendanceDate })
                .IsUnique();
        }
    }
}
