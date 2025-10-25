using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class ApplicationDBContext : DbContext
    {

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
            
        }


        public DbSet<Student> Students { get; set; }
        public DbSet<StudentProfile> StudentProfiles { get; set; }

        public DbSet<Enrollment> Enrollments { get; set; }

        public DbSet<StudentCourse> StudentCourses { get; set; }


        public DbSet<Course> Course { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            base.OnModelCreating(modelBuilder);



            // student one to one with student  profile 
            modelBuilder.Entity<Student>()
                .HasOne(s => s.StudentProfile)
                .WithOne(sp => sp.Student)
                .HasForeignKey<StudentProfile>(sp => sp.StudentID)
                .OnDelete(DeleteBehavior.Cascade)
                ;


            
            // this is the composte key 

            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });
            // student and student couse realtionship

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudentCourses)
                .HasForeignKey(sc => sc.StudentId)
                .OnDelete(DeleteBehavior.Cascade);



            modelBuilder.Entity<StudentCourse>()
                .HasOne( sc => sc.Course)
                .WithMany(  c => c.StudentCourses)
                .HasForeignKey( sc => sc.CourseId)
                .OnDelete (DeleteBehavior.Cascade);


            modelBuilder.Entity<Enrollment>()
               .HasOne(e => e.Student)                  // Enrollment has one Student
               .WithMany(s => s.Enrollments)            // Student has many Enrollments
               .HasForeignKey(e => e.StudentId)         // Foreign key is StudentId
               .OnDelete(DeleteBehavior.Cascade);

            // Index on Student Email for faster lookups
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email)
                .IsUnique();

            // Index on Course Code
            modelBuilder.Entity<Course>()
                .HasIndex(c => c.CourseCode)
                .IsUnique();

            // Default values
            modelBuilder.Entity<StudentCourse>()
                .Property(sc => sc.EnrollmentDate)
                .HasDefaultValueSql("GETDATE()");

            // Seed data (optional)
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, CourseName = "Mathematics", CourseCode = "MATH101", Credits = 3 },
                new Course { Id = 2, CourseName = "Computer Science", CourseCode = "CS101", Credits = 4 },
                new Course { Id = 3, CourseName = "Physics", CourseCode = "PHY101", Credits = 3 }
            );



        }



    }
}
