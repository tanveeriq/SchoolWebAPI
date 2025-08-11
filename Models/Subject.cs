namespace SchoolWebAPI.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public int ClassId { get; set; }
        public int TeacherId { get; set; }
    }

}
