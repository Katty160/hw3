using Microsoft.EntityFrameworkCore;
using Shop.Storage;
using System.Linq;
using System.Linq.Expressions;

namespace Shop.Storage.Repositories.Base
{
    public abstract class BaseRepository<T> where T : class
    {
        protected readonly ShopContext _context;

        protected BaseRepository(ShopContext context)
        {
            _context = context;
        }

        public virtual ValueTask<T?> Get(int id)
        {
            return _context.Set<T>().FindAsync(id);
        }

        public virtual async Task<T> Add(T entity)
        {
            _context.Set<T>().Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task<T> Update(T entity)
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task Delete(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id)
                ?? throw new KeyNotFoundException();

            _context.Remove(entity);
            await _context.SaveChangesAsync();
        }
        public IQueryable<T> Query()
        {
            return _context.Set<T>().AsQueryable();
        }

        public virtual async Task<IEnumerable<T>> GetFilteredAsync(Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            int page = 1,
            int pageSize = 10)
        {
            IQueryable<T> query = _context.Set<T>();

            if (filter != null)
                query = query.Where(filter);

            if (orderBy != null)
                query = orderBy(query);

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

    }
}
