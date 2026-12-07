
using System.Text.Json;
using WebSocketSharp;

public class WebSocketSharpClient : IDisposable
{
    private readonly WebSocket _ws;
    private readonly string _url;

    public WebSocketSharpClient(string url)
    {
        _url = url;
        _ws = new WebSocket(url);

        _ws.SslConfiguration.EnabledSslProtocols = System.Security.Authentication.SslProtocols.Tls12 |
                                                   System.Security.Authentication.SslProtocols.Tls13;


        // Voeg event handlers toe voor logging
        _ws.OnMessage += (sender, e) =>
            Console.WriteLine($"Received message: {e.Data}");
        _ws.OnError += (sender, e) =>
            Console.WriteLine($"Error: {e.Message}");
        _ws.OnClose += (sender, e) =>
            Console.WriteLine("Connection closed");
    }

    public async Task Connect()
    {
        try
        {
            _ws.Connect();
            Console.WriteLine($"Connected to {_url}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Connection failed: {ex.Message}");
            throw;
        }
    }

    public void SendFrame(FramesUpdateDTO frameData)
    {
        if (!_ws.IsAlive)
        {
            throw new InvalidOperationException("WebSocket is not connected");
        }

        var json = JsonSerializer.Serialize(frameData);
        _ws.Send(json);
    }

    public void Dispose()
    {
        _ws?.Close(CloseStatusCode.Normal);
    }
}
