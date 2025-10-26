using WebApplication1.Models;

namespace WebApplication1.repository
{
    public interface ICourseRepository  : IRepository<Course>
    {


        Task<Course> GetCourseWithStudentId(int studentId);
        Task<IEnumerable<Course>> GeteCoursesWithStudent(); 

    }
}
