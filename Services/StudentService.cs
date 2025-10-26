using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using WebApplication1.Data;
using WebApplication1.Dto;
using WebApplication1.Models;
using WebApplication1.repository;

namespace WebApplication1.Services
{
    public class StudentService : IStudentServce
    {

        private readonly StudentRepository _repo;
        private readonly ApplicationDBContext _context;



        public StudentService(StudentRepository repo, ApplicationDBContext context)
        {

            _repo = repo;
            _context = context;


        }

        private StudentDto MapToDto(Student Student)
        {
            return new StudentDto
            {
                Id = Student.Id,
                Name = Student.Name,
                Email = Student.Email,
                DateOfBirth = Student.DateOfBirth,
            };

        }

        private StudentDto MapToDtoWithRelations(Student student)
        {
            var dto = MapToDto(student);

            if (student.StudentProfile != null)
            {
                dto.Profile = new StudentProfileDto
                {
                    Id = student.StudentProfile.Id,
                    StudentId = student.StudentProfile.StudentID,
                    Address = student.StudentProfile.Address,
                    PhoneNumber = student.StudentProfile.PhoneNumber,
                    EmergencyContact = student.StudentProfile.EmergencyContact
                };
            }

            dto.Courses = student.StudentCourses?.Select(sc => new CourseDto
            {
                Id = sc.Course.Id,
                CourseName = sc.Course.CourseName,
                CourseCode = sc.Course.CourseCode,
                Credits = sc.Course.Credits,
                Grade = sc.Grade,
                EnrollmentDate = sc.EnrollmentDate
            }).ToList() ?? new List<CourseDto>();

            dto.Enrollments = student.Enrollments?.Select(e => new EnrollmentDto
            {
                Id = e.Id,
                StudentId = e.StudentId,
                Semester = e.Semester,
                Year = e.Year,
                Status = e.Status
            }).ToList() ?? new List<EnrollmentDto>();

            return dto;
        }

        public async Task<StudentDto> CreateStudentAsync(CreateStudentDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                DateOfBirth = dto.DateOfBirth,
            };

            var created = await _repo
                .AddAsync(student);
            return MapToDto(created);


        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _repo.FindAsync(s => s.Id == id);

            if (student != null)
            {
                await _repo.DeleteAsync(id);
                return true;

            }
            return false;
        }

        public Task<bool> EnrollStudentInCourseAsync(EnrollStudentInCourseDto dto)
        {
            throw new NotImplementedException();
        }

        public async  Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
        {

            var students = await _repo.GetAllAsync();

            return students.Select( MapToDto );
           
            
        }

        public  async  Task<StudentDto?> GetStudentByIdAsync(int id)
        {

             var student = await _repo.GetByIdAsync(id);

            return MapToDto(student);
            
        }

        public async Task<StudentDto?> GetStudentWithCoursesAsync(int id)
        {
            var student = await _repo.GetStudentWithCoursesAsync(id);
            return student == null ? null : MapToDtoWithRelations(student);

        }

        public async Task<StudentDto?> GetStudentWithProfileAsync(int id)
        {


            var student = await _repo.GetStudentWithProfileAsync(id);
            return student == null ? null : MapToDtoWithRelations(student);

            
        }

        public  async Task<bool> UnenrollStudentFromCourseAsync(int studentId, int courseId)
        {

            var studentCourse = await _context.StudentCourses
               .FirstOrDefaultAsync(sc => sc.StudentId == studentId && sc.CourseId == courseId);

            if (studentCourse == null) return false;

            _context.StudentCourses.Remove(studentCourse);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<StudentDto?> UpdateStudentAsync(int id, UpdateStudentDto dto)
        {
            var student = await _repo.GetByIdAsync(id);
            if (student == null) return null
                    ;

            student.Name = dto.Name;
            student.Email = dto.Email;
            student.DateOfBirth = dto.DateOfBirth;
            await _repo.UpdateAsync(student);



            return MapToDto(student);

        }



    }
}
