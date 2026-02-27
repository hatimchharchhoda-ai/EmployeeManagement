using System.ComponentModel.DataAnnotations;

namespace newww.DTOs
{
    public class CreateEmployeeDto
    {
        [Required]
        public int PolicyId { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Email { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
