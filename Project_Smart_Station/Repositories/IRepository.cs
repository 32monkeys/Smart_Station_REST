namespace Smart_Station_REST.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(DateTimeOffset? startDate = null, DateTimeOffset? endDate = null);
        Task<T> GetByIdAsync(int id);
        Task<T> AddAsync(T obj);
        Task<T> UpdateAsync(T obj);
        Task<T> DeleteAsync(int id);
    }
}
