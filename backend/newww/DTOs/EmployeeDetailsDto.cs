namespace newww.DTOs
{
    public class EmployeeDetailsDto
    {
        public int Id { get; set; }
        public int PolicyId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }

        public List<AttendanceDto>? AttendanceRecords { get; set; }
    }
}
