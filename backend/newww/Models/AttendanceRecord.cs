using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace newww.Models
{
    public class AttendanceRecord
    {
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public DateTime AttendanceDate { get; set; }

        [Required]
        public string Status { get; set; }

        [Required, Range(0, 24, ErrorMessage = "Hours must be Between 0 to 24.")]
        public double HoursWorked { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee Employees { get; set; }
    }
}
