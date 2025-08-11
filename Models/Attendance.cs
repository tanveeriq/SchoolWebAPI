namespace SchoolWebAPI.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }
        public int StudentId { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } // Present, Absent, Leave
        public string Remarks { get; set; }
    }

}
