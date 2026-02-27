using System.ComponentModel.DataAnnotations;

namespace newww.Models
{
    public class Policie
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public double MinDailyHours { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}
