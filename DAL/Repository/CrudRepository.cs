using Microsoft.EntityFrameworkCore;
using Models;

namespace DAL.Repository
{
    public class CrudRepository<T, TKey> : Services.Interfaces.ICrudService<T, TKey> where T : class
    {
        protected readonly MyContext _context;
        protected readonly Func<T, TKey> _getIdFunc;
        protected readonly Action<T, TKey> _setIdAction;

        public CrudRepository(MyContext context, Func<T, TKey> getIdFunc, Action<T, TKey> setIdAction)
        {
            _context = context;
            _getIdFunc = getIdFunc;
            _setIdAction = setIdAction;
        }

        public async Task<TKey> CreateAsync(T entity)
        {
            _context.Set<T>().Add(entity);
            await _context.SaveChangesAsync();
            return _getIdFunc(entity);
        }

        public async Task DeleteAsync(TKey id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            if (entity is not null)
            {
                _context.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public virtual async Task UpdateAsync(TKey id, T entity)
        {
            _setIdAction(entity, id);
            _context.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToArrayAsync();
        }

        public async Task<T?> GetByIdAsync(TKey id, bool includeRelated = false)
        {
            if (includeRelated)
            {
                // Assuming T has a navigation property named "RelatedEntities"
                return await Include().FirstOrDefaultAsync(e => _getIdFunc(e).Equals(id));
            }
            else
            {
                return await _context.Set<T>().FindAsync(id);
            }
        }

        protected virtual IQueryable<T> Include()
        {
            return _context.Set<T>();
        }
    }
}
