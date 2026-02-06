using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Helpers;

public class RealtimeCominucation : Hub
{
    ConcurrentDictionary<string, string> userConnections = new ConcurrentDictionary<string, string>();

    private void AddUserConnection(string username, string connectionId)
    {
        if (userConnections.TryGetValue(username, out var connection))
        {
            userConnections.TryUpdate(username, connectionId, connection);
        }
        else
        {
            userConnections.TryAdd(username, connectionId);
        }
    }

    public async Task RegisterUser(string username)
    {
        if (Context?.ConnectionId != null)
        {
            AddUserConnection(username, Context.ConnectionId);
        }
    }

    public async Task DeploymentLog(string user, string message)
    {
        if (Context?.ConnectionId != null)
            if (userConnections.TryGetValue(user, out var connection))
                await Clients.Client(connection).SendAsync("DeploymentLog", user, message);
    }
}
