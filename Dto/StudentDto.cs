namespace WebApplication1.Dto
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public StudentProfileDto? Profile { get; set; }
        public List<CourseDto> Courses { get; set; } = new();
        public List<EnrollmentDto> Enrollments { get; set; } = new();
    }



    public class CreateStudentDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }

    }


     public class UpdateStudentDto
    {


        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }


    }
}
