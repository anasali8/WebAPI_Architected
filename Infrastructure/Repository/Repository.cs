using Lab1.Core.Interfaces;
using Lab1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Lab1.Infrastructure.Repository
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        private readonly AppDbContext _context;

        protected DbSet<TEntity> _dbSet;
        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }

        public async Task AddAsync(TEntity entity) => await _dbSet.AddAsync(entity);


        public async void Delete(TEntity entity)
        {
            if (entity != null)
            {
                _dbSet.Remove(entity);
            }
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync() 
            => await _dbSet.ToListAsync();



        public async Task<TEntity> GetByIdAsync(int id)
        {
            var model = await _dbSet.FindAsync(id);
            if (model != null)
            {
                return model;
            }
            else
            {
                return null;
            }
        }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();



        public void Update(TEntity entity)
        {
            _dbSet.Update(entity);
        }
    }
}
