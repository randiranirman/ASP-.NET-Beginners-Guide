using WebApplication1.Models;

namespace WebApplication1.repository
{
    public interface IStudentRepository: IRepository<Student>
    {
        Task<Student?> GetStudentWithProfileAsync(int id);
        Task<Student?> GetStudentWithCoursesAsync(int id);
        Task<Student?> GetStudentWithEnrollmentsAsync(int id);
        Task<Student?> GetStudentWithAllRelationsAsync(int id);
        Task<IEnumerable<Student>> GetStudentsWithCoursesAsync();

    }
}
