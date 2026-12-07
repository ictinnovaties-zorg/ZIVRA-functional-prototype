using QSD_Client_plugin.Utils;
using WebSocketSharp;
using WebSocketSharp.Net;

namespace QSD_Client_plugin.communication;

public class WebSocketClient
{
    private static WebSocketClient? _instance;
    private static readonly object Lock = new();
    private readonly Guid _clientId;
    private readonly Guid _gameId;

    private WebSocket? _webSocket;

    private string ServerUrl => EnvironmentalVariablesUtils.GetZivraWebsocketUrl();

    public WebSocketClient(Guid gameId, Guid clientId)
    {
        _gameId = gameId;
        _clientId = clientId;
    }

    /// <summary>
    ///     Checks if the WebSocket is currently connected.
    /// </summary>
    public bool IsConnected => _webSocket != null && _webSocket.ReadyState == WebSocketState.Open;

    public static WebSocketClient GetInstance(Guid gameId, Guid clientId)
    {
        //First check if the instance has already been created, no lock here because, if the instance is already created, no thread will enter the lock block.
        if (_instance == null)
            //Then lock to make sure that only one thread can enter the lock block and initialize the singleton instance.
            lock (Lock)
            {
                //After that check within the lock to see if another thread has entered the lock block and initialized the instance.
                if (_instance == null) _instance = new WebSocketClient(gameId, clientId);
            }

        return _instance;
    }

    /// <summary>
    ///     Method automatically called when the application starts.
    ///     Initiates the connection to the WebSocket server.
    /// </summary>
    private void Start()
    {
        Connect();
    }

    /// <summary>
    ///     Method automatically called when the application ends.
    ///     Ensures the WebSocket connection is closed properly.
    /// </summary>
    private void OnDestroy()
    {
        Disconnect();
    }


        public void Connect()
        {
            if (_webSocket != null && _webSocket.ReadyState == WebSocketState.Open)
            {
                Console.WriteLine("Already connected to WebSocket.");
                return;
            }

            Console.WriteLine($"Attempting WebSocket connection to {ServerUrl} ...");

            _webSocket = new WebSocket(ServerUrl);


        // Add Id's for authentication in the payload of each message
        _webSocket.SetCookie(new Cookie("gameId", _gameId.ToString()));
        _webSocket.SetCookie(new Cookie("clientId", _clientId.ToString()));
        if (ServerUrl.StartsWith("wss", StringComparison.OrdinalIgnoreCase))
        {
            _webSocket.SslConfiguration.EnabledSslProtocols = System.Security.Authentication.SslProtocols.Tls12;
        }

        _webSocket.OnOpen += (sender, e) => { Console.WriteLine("WebSocket connected!"); };

        _webSocket.OnMessage += (sender, e) =>
        {
            if (e.IsText) Console.WriteLine("Message received: " + e.Data);
        };

        _webSocket.OnError += (sender, e) => { Console.WriteLine("WebSocket error: " + e.Message); };

        _webSocket.OnClose += (sender, e) => { Console.WriteLine("WebSocket closed: " + e.Reason); };
            try
            {
                _webSocket.Connect();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"WebSocket connect failed: {ex.Message}");
                throw;
            }
    }


    /// <summary>
    ///     Sends a message to the server.
    /// </summary>
    public void SendMessage(string user, string message)
    {
        if (IsConnected)
        {
            _webSocket.Send(message);
            Console.WriteLine(user + " sent: " + message);
        }
        else
        {
            Console.WriteLine("WebSocket is not connected. Cannot send message.");
        }
    }

    /// <summary>
    ///     Terminates the connection with the WebSocket server.
    /// </summary>
    public void Disconnect()
    {
        if (_webSocket != null)
        {
            _webSocket.Close();
            _webSocket = null;
            Console.WriteLine("WebSocket disconnected.");
        }
    }
}