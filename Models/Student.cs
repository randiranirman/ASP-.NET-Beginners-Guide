using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]

        public  string Name { get; set; }


        [EmailAddress]


        public string Email { get; set; }
        [Phone]
        public string Phone { get; set; }

        public DateTime DateOfBirth { get; set; }

        public StudentProfile? StudentProfile { get; set; }


        //  many to many realtions ship  student can have multiple courses 
        public ICollection<StudentCourse> StudentCourses { get; set; }= new List<StudentCourse>();



        //  one to many student can have multiple enrollments 

        public ICollection<Enrollment> Enrollments { get; set; }= new List<Enrollment>();


    }
}
