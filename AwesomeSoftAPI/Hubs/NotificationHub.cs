using AwesomeSoftAPI.Services;
using Microsoft.AspNetCore.SignalR;

namespace AwesomeSoftAPI.Hubs
{
    public class NotificationHub : Hub
    {
        private readonly IConnectionNameService _connectionNameService;

        public NotificationHub(IConnectionNameService connectionNameService)
        {
            _connectionNameService = connectionNameService;
        }

        public void UpdateName(string name, string oldName)
        {
            if (string.IsNullOrWhiteSpace(oldName) == false)
            {
                _connectionNameService.RemoveConnection(oldName);
            }
            _connectionNameService.AddOrUpdateName(name, Context.ConnectionId);
        }
    }
}