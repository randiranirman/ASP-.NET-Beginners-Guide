using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.repository
{
    public class StudentRepository : Repository<Student>, IStudentRepository
    {
        public StudentRepository(ApplicationDBContext context) : base(context) { }
        
        public  async Task<IEnumerable<Student>> GetStudentsWithCoursesAsync(int id )
        {


            return await _context.Students.Include(s => s.StudentCourses).ThenInclude
                (st => st.Course).ToListAsync();








            
        }

        public async Task<IEnumerable<Student>> GetStudentsWithCoursesAsync()
        {
            return  await _context.Students.Include( s => s.StudentCourses)
                .ThenInclude( st => st.Course).ToListAsync();


        }

        public  async Task<Student?> GetStudentWithAllRelationsAsync(int id)
        {
            return await _context.Students.Include(s => s.StudentProfile)
               .Include(s => s.StudentCourses)
               .ThenInclude(sc => sc.Course)
               .Include(s => s.Enrollments)
               .FirstOrDefaultAsync(s => s.Id == id);

            
        }

        public async Task<Student?> GetStudentWithCoursesAsync(int id)
        {
            return await _context.Students.Include( s => s.StudentCourses).ThenInclude( st =>st.Course)
                .FirstOrDefaultAsync( s => s.Id == id);
        }

        public async Task<Student?> GetStudentWithEnrollmentsAsync(int id)
        {
            return await _context.Students.Include( s => s.Enrollments).FirstOrDefaultAsync( s =>s.Id == id);

        }

        public async  Task<Student?> GetStudentWithProfileAsync(int id)
        {
            return await _context.Students.Include(s => s.StudentProfile).FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
