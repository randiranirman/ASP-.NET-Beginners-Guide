using WebApplication1.Dto;

namespace WebApplication1.Services
{
    public interface IStudentServce
    {
        Task<IEnumerable<StudentDto>> GetAllStudentsAsync();
        Task<StudentDto?> GetStudentByIdAsync(int id);
        Task<StudentDto> CreateStudentAsync(CreateStudentDto dto);
        Task<StudentDto?> UpdateStudentAsync(int id, UpdateStudentDto dto);
        Task<bool> DeleteStudentAsync(int id);
        Task<StudentDto?> GetStudentWithProfileAsync(int id);
        Task<StudentDto?> GetStudentWithCoursesAsync(int id);
        Task<bool> EnrollStudentInCourseAsync(EnrollStudentInCourseDto dto);
        Task<bool> UnenrollStudentFromCourseAsync(int studentId, int courseId);
    }
}
