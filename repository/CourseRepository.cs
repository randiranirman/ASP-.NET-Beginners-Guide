using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.repository
{
    public class CourseRepository
        :  Repository<Course> , ICourseRepository
    {
        public CourseRepository(ApplicationDBContext context) : base(context) { }
       
        public async Task<Course?> GetCourseWithStudentId(int courseId)
        {

            return await _context.Course.Include(c => c.StudentCourses).ThenInclude(sc => sc.Student)
                .FirstOrDefaultAsync(c => c.Id == courseId);
            
        }

        public  async Task<IEnumerable<Course>> GeteCoursesWithStudent()
        {
            

            return  await _context.Course.Include( c => c.StudentCourses).ThenInclude( sc => sc.Student)
                .ToListAsync();

        }
    }
}
