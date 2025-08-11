namespace SchoolWebAPI.Models
{
    public class Mark
    {
        public int MarkId { get; set; }
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
        public int ExamId { get; set; }
        public float MarksObtained { get; set; }
        public float TotalMarks { get; set; }
    }

}
