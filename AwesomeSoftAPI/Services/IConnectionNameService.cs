namespace AwesomeSoftAPI.Services
{
    public interface IConnectionNameService
    {
        IEnumerable<string> GetConnectionIdsFromNames(IEnumerable<string> names);

        void AddOrUpdateName(string connectionName, string connectionId);

        void RemoveConnection(string connectionId);
    }
}
