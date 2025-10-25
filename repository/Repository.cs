using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using WebApplication1.Data;

namespace WebApplication1.repository
{
    public class Repository<T> : IRepository<T> where T : class

    {
        protected readonly ApplicationDBContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(ApplicationDBContext context )
        {

            _context = context;
            _dbSet = context.Set<T>();

        }
        public virtual async  Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity;
            
        }

        public virtual async Task DeleteAsync(int id)
        {
            

            var entity =  await GetByIdAsync(id);
            if( entity != null)
            {
                _dbSet.Remove( entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            


            if( await GetByIdAsync( id) != null)
            {

                return true;
            }
            return false;
        }

        public virtual async  Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
            
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
            
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public  virtual async Task UpdateAsync(T entity)
        {

             _dbSet.Update(entity);
            await _context.SaveChangesAsync();
           
        }
    }
}
