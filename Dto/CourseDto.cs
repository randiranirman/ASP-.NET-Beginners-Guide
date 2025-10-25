namespace WebApplication1.Dto
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public int Credits { get; set; }
        public string? Grade { get; set; }
        public DateTime? EnrollmentDate { get; set; }
    }

    public class CreateCourseDto
    {
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public int Credits { get; set; }
    }

    public class UpdateCourseDto
    {
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public int Credits { get; set; }
    }

}
