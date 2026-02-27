using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace newww.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        public int PolicyId { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [ForeignKey("PolicyId")]
        public Policie Policies { get; set; }

        public ICollection<AttendanceRecord> AttendanceRecords { get; set; }
    }
}
