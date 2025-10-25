namespace WebApplication1.Dto
{
    public class EnrollmentDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string Semester { get; set; }
        public int Year { get; set; }
        public string Status { get; set; }
    }


    public class CreateEnrollmentDto
    {
        public int StudentId { get; set; }
        public string Semester { get; set; }
        public int Year { get; set; }
        public string Status { get; set; }
    }


    public class UpdateEnrollmentDto
    {
        public string Semester { get; set; }
        public int Year { get; set; }
        public string Status { get; set; }
    }
}
