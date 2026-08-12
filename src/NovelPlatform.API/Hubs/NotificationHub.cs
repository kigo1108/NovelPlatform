using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace NovelPlatform.API.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {

    }
}
