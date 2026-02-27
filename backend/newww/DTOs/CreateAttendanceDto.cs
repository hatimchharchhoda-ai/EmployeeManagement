namespace newww.DTOs
{
    public class CreateAttendanceDto
    {
        public int EmployeeId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public string Status { get; set; }
        public double HoursWorked { get; set; }
    }
}
