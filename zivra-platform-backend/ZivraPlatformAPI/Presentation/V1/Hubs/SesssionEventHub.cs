using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using ZivraPlatformAPI.Presentation.V1.Hubs.Contracts;

namespace ZivraPlatformAPI.Presentation.V1.Hubs
{
    [Authorize(Roles = "Patient")]
    public class SesssionEventsHubV1 : Hub<ISessionClient>
    {
    }
}
