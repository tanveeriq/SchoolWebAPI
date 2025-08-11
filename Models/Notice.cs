namespace SchoolWebAPI.Models
{
    public class Notice
    {
        public int NoticeId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate { get; set; }
        public int PostedByUserId { get; set; }
    }

}
