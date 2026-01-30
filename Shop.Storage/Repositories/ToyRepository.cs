using Microsoft.EntityFrameworkCore;
using Shop.Domain.Interfaces.Repositories;
using Shop.Domain.Models;
using Shop.Domain.Wrappers;
using Shop.Storage.Repositories.Base;
using System;

namespace Shop.Storage.Repositories
{
    public class ToyRepository : BaseRepository<Toy>, IToyRepository
    {
        public ToyRepository(ShopContext context) : base(context)
        {
        }

        // ================= GetAllAsync =================
        public async Task<IEnumerable<Toy>> GetAllAsync()
        {
            return await _context.Toys.AsNoTracking().ToListAsync();
        }

        // ================= GetFilteredAsync =================
        public async Task<IEnumerable<Toy>> GetFilteredAsync(ToyFilter filter)
        {
            var query = _context.Toys.AsQueryable();

            // Фільтр по назві
            if (!string.IsNullOrEmpty(filter.Name))
            {
                query = query.Where(t => t.Name.Contains(filter.Name));
            }

            // Сортування
            if (filter.Newest == true)
            {
                query = query.OrderByDescending(t => t.Id);
            }
            else if (filter.OrderByAscending)
            {
                query = query.OrderBy(t => t.Price);
            }
            else
            {
                query = query.OrderByDescending(t => t.Price);
            }

            // Пагінація
            var offset = filter.Offset <= 0 ? 0 : filter.Offset;
            var limit = filter.Limit <= 0 ? 10 : filter.Limit;

            return await query
                .Skip(offset)
                .Take(limit)
                .AsNoTracking()
                .ToListAsync();
        }

        // ================= GetToys (PagedList) =================
        public async Task<PagedList<Toy>> GetToys(ToyFilter filter)
        {
            var query = _context.Toys.AsQueryable();

            if (!string.IsNullOrEmpty(filter.Name))
            {
                query = query.Where(t => t.Name.Contains(filter.Name));
            }

            if (filter.Newest == true)
            {
                query = query.OrderByDescending(t => t.Id);
            }
            else if (filter.OrderByAscending)
            {
                query = query.OrderBy(t => t.Price);
            }
            else
            {
                query = query.OrderByDescending(t => t.Price);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip(filter.Offset <= 0 ? 0 : filter.Offset)
                .Take(filter.Limit <= 0 ? 10 : filter.Limit)
                .AsNoTracking()
                .ToArrayAsync();

            return new PagedList<Toy>
            {
                TotalCount = totalCount,
                Items = items,
                Limit = filter.Limit,
                Offset = filter.Offset
            };
        }
    }
}
