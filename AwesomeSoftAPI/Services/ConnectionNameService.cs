using System.Collections.Concurrent;

namespace AwesomeSoftAPI.Services
{
    public class ConnectionNameService : IConnectionNameService
    {
        private readonly ConcurrentDictionary<string, string> _nameToConnectionId = [];

        public IEnumerable<string> GetConnectionIdsFromNames(IEnumerable<string> names)
        {
            return names.Where(_nameToConnectionId.ContainsKey).Select(names => _nameToConnectionId[names]).ToList();
        }

        public void AddOrUpdateName(string connectionName, string connectionId)
        {
            _nameToConnectionId.AddOrUpdate(connectionName, connectionId, (cName, cId) => connectionId);
        }

        public void RemoveConnection(string connectionId)
        {
            _nameToConnectionId.TryRemove(_nameToConnectionId.FirstOrDefault(c => c.Value == connectionId));
        }
    }
}
