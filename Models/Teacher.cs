namespace SchoolWebAPI.Models
{
    public class Teacher
    {
            public int TeacherId { get; set; }
            public int UserId { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Gender { get; set; }
            public DateTime DateOfBirth { get; set; }
            public string Contact { get; set; }
            public string Address { get; set; }
            public DateTime HireDate { get; set; }
            public string Qualification { get; set; }

    }
}
