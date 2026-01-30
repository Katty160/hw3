using System.Linq.Expressions;

namespace Shop.Domain.Interfaces.Repositories.Base
{
    public interface IBaseRepository<T> where T : class
    {
        ValueTask<T?> Get(int id);
        Task<T> Add(T entity);
        Task<T> Update(T entity);
        Task Delete(int id);

        Task<IEnumerable<T>> GetFilteredAsync(
            Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            int page = 1,
            int pageSize = 10);
        IQueryable<T> Query();

    }

}
