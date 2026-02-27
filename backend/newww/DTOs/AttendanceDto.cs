namespace newww.DTOs
{
    public class AttendanceDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set;  }
        public DateTime AttendanceDate { get; set; }
        public string Status { get; set; }
        public double HoursWorked { get; set; }
    }
}
