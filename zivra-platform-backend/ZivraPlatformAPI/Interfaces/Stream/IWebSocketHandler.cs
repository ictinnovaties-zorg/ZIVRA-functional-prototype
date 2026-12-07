using System.Net.WebSockets;

public interface IWebSocketHandler
{
    Task HandleWebSocketConnection(WebSocket webSocket);
    Task ReceiveFrameData(string message);
}
