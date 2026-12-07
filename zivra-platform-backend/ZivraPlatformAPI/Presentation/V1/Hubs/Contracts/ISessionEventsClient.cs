using ZivraPlatformAPI.Presentation.V1.Hubs.Contracts.Events;

namespace ZivraPlatformAPI.Presentation.V1.Hubs.Contracts;

public interface ISessionClient
{
    Task SessionStarted(SessionStartedEventV1 evt);

    Task SessionStopped(SessionStoppedEventV1 evt);
}
