namespace Smart_Station_REST.Services
{
    public interface IConsumeRESTService<T>
    {
        public Task<T> Get(string APIQuery = null);
    }
}
