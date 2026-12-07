using Newtonsoft.Json;
using QSD_Client_plugin.communication;
using QSD_Client_plugin.interfaces;
using QSD_Client_plugin.models;
using QSD_Client_plugin.Models;
using QSD_Client_plugin.Models.Dto;
using QSD_Client_plugin.Utils;
using System.Diagnostics;

namespace QSD_Client_plugin.Services;

/// <summary>
///     Represents a client that connects to the Zivra server.
/// </summary>
public class ZivraClient
{
    private readonly Guid _clientId;
    private readonly IDataCache<BvhTransformer> _dataCache;
    private readonly Guid _gameId;
    public WebSocketClient _webSocketClient;
    private readonly ZivraApi<string> _zivraAPI;
    private Guid? CurrentHierarchy;
    public int ExerciseId;
    public string? JwtToken;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="gameId">Identifier which can be requested via Zivra platform</param>
    /// <param name="clientId">Identifier which can be requested via Zivra platform</param>
    /// <param name="persistentDataPath">Local path for caching to store locally on the VR headset</param>
    /// <param name="apiUrl">Backend API URL. Must be provided from user_config.json.</param>
    /// <param name="websocketUrl">WebSocket URL. Must be provided from user_config.json.</param>
    public ZivraClient(Guid gameId, Guid clientId, string persistentDataPath, string? apiUrl = null, string? websocketUrl = null)
    {
        _gameId = gameId;
        _clientId = clientId;

        // URLs are now mandatory - they must be provided from user_config.json
        if (string.IsNullOrWhiteSpace(apiUrl))
            throw new ArgumentException("API URL is required. Please provide 'backendApiUrl' in user_config.json.", nameof(apiUrl));
        
        if (string.IsNullOrWhiteSpace(websocketUrl))
            throw new ArgumentException("WebSocket URL is required. Please provide 'backendWebSocketUrl' in user_config.json.", nameof(websocketUrl));

        // Configure URLs
        EnvironmentalVariablesUtils.SetZivraApiUrl(apiUrl);
        EnvironmentalVariablesUtils.SetZivraWebsocketUrl(websocketUrl);

        _webSocketClient = WebSocketClient.GetInstance(clientId, gameId);
        _zivraAPI = new ZivraApi<string>(apiUrl);

        // Create a unique storage path for the client and game
        var storagePath = Path.Combine(persistentDataPath, clientId.ToString(), gameId.ToString());
        //_dataCache = new LocalStorageBvhDataCache(storagePath);
    }

    public async Task StartGame(StartGameDTO startGameDTO)
    {
        // If websocketclient is already connected
        if (_webSocketClient.IsConnected) return;
        if (JwtToken == null)
        {
            throw new Exception("You need to login first");
        }
        var response = await _zivraAPI.CallStartGameEndpoint(startGameDTO,JwtToken);
        ExerciseId = response.Id;
        // Connect if there's no connection
        _webSocketClient.Connect();
        Reset();
    }
    public async Task<GameDTO> GetGameById(int gameId)
    {
        if (JwtToken == null)
        {
            throw new Exception("You need to login first");
        }

        return await _zivraAPI.GetGameById(gameId, JwtToken);
    }

    public void StopGame()
    {
        // Ww are still offline and could not update, store locally
        if (CurrentHierarchy == null)
            /*_dataCache.SaveData(DateTime.Now.ToString("yyyy’-‘MM’-‘dd’T’HH’:’mm’:’ss"), _bvhTransformer);*/

        _webSocketClient.Disconnect();
    }

    public void Reset()
    {
        CurrentHierarchy = null;
    }

    public async Task Login(string Email,string Password)
    {
        JwtToken = await _zivraAPI.LoginEndpoint(Email, Password);
    }

    public async Task FinishGame(FinishGameDTO finishGameDTO)
    {
        if (JwtToken == null)
        {
            throw new Exception("You need to login first");
        }
        await _zivraAPI.FinishGame(finishGameDTO, JwtToken);
        _webSocketClient.Disconnect();
    }

}