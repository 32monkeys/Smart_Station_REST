namespace Smart_Station_REST.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<T> AddAsync(T obj);
        Task<T> UpdateAsync(T obj);
        Task<T> DeleteAsync(int id);
    }
}
