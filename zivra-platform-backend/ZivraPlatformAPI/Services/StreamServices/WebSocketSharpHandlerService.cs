
using System.Text;
using System.Text.Json;
using WebSocketSharp;
using System.Net.WebSockets;
using ZivraPlatformAPI.Interfaces.Stream;
using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.DTOs;

public class WebSocketSharpHandler : IWebSocketHandler
{
    private readonly IStreamManagerService _streamManager;
    private readonly ILogger<WebSocketSharpHandler> _logger;
    private readonly ILiveService _liveService;

    public WebSocketSharpHandler(IStreamManagerService streamManager, ILogger<WebSocketSharpHandler> logger, ILiveService liveService)
    {
        _streamManager = streamManager;
        _logger = logger;
        _liveService = liveService;
    }

    public async Task HandleWebSocketConnection(System.Net.WebSockets.WebSocket webSocket)
    {
        try
        {
            var buffer = new byte[512];
            var stringBuilder = new StringBuilder();

            WebSocketReceiveResult receiveResult;

            do
            {
                receiveResult = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                if (receiveResult.Count == 0)
                {
                    continue;
                }

                var chunk = Encoding.UTF8.GetString(buffer, 0, receiveResult.Count);
                stringBuilder.Append(chunk);
                _logger.LogInformation($"Appending websocket incoming chunk. Current string size is: {stringBuilder.Length}");

                if (receiveResult.EndOfMessage)
                {
                    var completeMessage = stringBuilder.ToString();

                    stringBuilder.Clear();
                    // Process the complete message
                    await ReceiveFrameData(completeMessage);
                }
            }
            while (!receiveResult.CloseStatus.HasValue);

            await webSocket.CloseAsync(
                receiveResult.CloseStatus.Value,
                receiveResult.CloseStatusDescription,
                CancellationToken.None);
        }
        catch (Exception ex)
        {
            _logger.LogError($"WebSocket error: {ex.Message}");
            throw;
        }
    }

    public async Task ReceiveFrameData(string message)
    {
        try
        {
            var frameData = JsonSerializer.Deserialize<FramesUpdateDTO>(message);
            if (frameData == null)
            {
                _logger.LogWarning("Received null frameData from WebSocket");
                return;
            }

            var clientData = new BvhReceiveClientData(
               frameData.Id,
               new BvhFileFrame(frameData.Frames)
           );

            // Send over Signal-R to live front-end
            //await _liveService.InformLiveRecipients(frameData.Id, frameData.Frames);

            _streamManager.SendFrame(clientData);
        }
        catch (JsonException ex)
        {
            _logger.LogError($"Failed to deserialize WebSocket message: {ex.Message}");
            throw;
        }
    }
}
