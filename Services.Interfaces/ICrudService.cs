namespace Services.Interfaces
{
    public interface ICrudService<T, TKey>
    {
        Task<TKey> CreateAsync(T entity);
        Task<T?> GetByIdAsync(TKey id, bool includeRelated = false);
        Task<IEnumerable<T>> GetAllAsync();
        Task UpdateAsync(TKey id, T entity);
        Task DeleteAsync(TKey id);
    }
}
