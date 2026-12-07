using Microsoft.AspNetCore.SignalR;
using ZivraPlatformAPI.Interfaces.Repositories;
using ZivraPlatformAPI.Interfaces.Stream;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.DTO;
using ZivraPlatformAPI.Models.DTOs;
using ZivraPlatformAPI.Models.Motion;
using ZivraPlatformAPI.Services.Motion;


namespace ZivraPlatformAPI.Presentation.V1.Controllers
{
    public class StreamHubController(IStreamManagerService streamMgr, ILiveService liveService,
        IBvhFileStorageService bvhFileStorageService, GameManager gameManager) : Hub
    {
        private readonly IStreamManagerService _streamMgr = streamMgr;
        private readonly ILiveService _liveService = liveService;
        private readonly IBvhFileStorageService _bvhFileService = bvhFileStorageService;
        private readonly GameManager _gameManager = gameManager;

        /// <summary>
        /// Possible endpoint for the vrgame to connect to. Currently we use the WebSocketSharpHandlerService so this is not used.
        /// Documentation of this could not be found
        /// </summary>
        public async Task SendFrame(FramesUpdateDTO framesUpdateDTO)
        {
            // Server is a proxy and passes packet to front-end client for live watching.
            await _liveService.InformLiveRecipients(framesUpdateDTO.Id, framesUpdateDTO.Frames,null);

            BvhReceiveClientData clientData = new(framesUpdateDTO.Id, new BvhFileFrame(framesUpdateDTO.Frames));
            _streamMgr.SendFrame(clientData);
        }



        /// <summary>
        /// Websocket connection for the client to connect to receive bvhfile data.
        /// </summary>
        /// <param name="configs">
        ///     new () { MotionType = "RangeOfMotion", Bones = new List<BoneMotionAnalysis> { new BoneMotionAnalysis("L_Wrist", 'x') }
        ///     Example of a calculation with multiple bones.
        ///     new() { MotionType = "Pinch", Bones = new List<string> { "L_Thumb", "L_IndexFinger" } }
        /// </param>
        public async Task SubscribeToLive(Guid bvhGuid,int gameId, List<MotionAnalysisConfig> configs)
        {
            // Client subscribes because if the bvhfile gets updated the frontend also has to be updated.
            await _liveService.Subscribe(Context.ConnectionId, bvhGuid);

            Console.WriteLine($"Client {Context.ConnectionId} subscribed to {bvhGuid}");

            BvhMotionAnalyseService analyzer = new(_bvhFileService, _liveService,_gameManager,configs,gameId);
            analyzer.AnalyzeBvh(bvhGuid);
        }
    }
}
