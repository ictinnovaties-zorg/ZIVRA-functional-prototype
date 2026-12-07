using ZivraPlatformAPI.Models.Motion;

namespace ZivraPlatformAPI.Interfaces.Stream;

public interface ILiveService
{
    public Task InformLiveRecipients(Guid guid, float[] frames,List<MotionResult> results);
    public Task Subscribe(string connectionId, Guid guid);
}
