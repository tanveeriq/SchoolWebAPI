namespace SchoolWebAPI.Models
{
    public class Exam
    {
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public int ClassId { get; set; }
        public DateTime ExamDate { get; set; }
    }

}
