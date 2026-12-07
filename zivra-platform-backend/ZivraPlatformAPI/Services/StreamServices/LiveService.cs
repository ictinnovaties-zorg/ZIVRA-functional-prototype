namespace ZivraPlatformAPI.Services.StreamServices;

using Microsoft.AspNetCore.SignalR;
using ZivraPlatformAPI.Presentation.V1.Controllers;
using ZivraPlatformAPI.Interfaces.Stream;
using ZivraPlatformAPI.Models.Motion;

public class LiveService : ILiveService
{
    private readonly IHubContext<StreamHubController> _streamHub;

    public LiveService(IHubContext<StreamHubController> streamHub)
    {
        _streamHub = streamHub;
    }

    public async Task InformLiveRecipients(Guid guid, float[] frames,List<MotionResult> motionResults)
    {
        MotionDataDTO motionDataDTO = new MotionDataDTO();
        motionDataDTO.BvhFrame = frames;
        motionDataDTO.Result = motionResults;

        await _streamHub.Clients.Group($"live_{guid}").SendAsync("ReceiveLive", motionDataDTO);
    }

    public async Task Subscribe(string connectionId, Guid guid)
    {

        await _streamHub.Groups.AddToGroupAsync(connectionId, $"live_{guid}");
    }
}
