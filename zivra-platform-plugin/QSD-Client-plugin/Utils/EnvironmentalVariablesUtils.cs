namespace QSD_Client_plugin.Utils;

/// <summary>
/// Helper class to manage backend URLs dynamically (must be set via ZivraClient constructor).
/// URLs are no longer read from embedded configuration files - they must be provided from Unity.
/// </summary>
internal static class EnvironmentalVariablesUtils
{
    private static string? _apiUrl;
    private static string? _websocketUrl;

    /// <summary>
    /// Sets the API URL dynamically. Must be called before using the plugin.
    /// </summary>
    public static void SetZivraApiUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("API URL cannot be null or empty.", nameof(url));
        _apiUrl = url;
    }

    /// <summary>
    /// Sets the WebSocket URL dynamically. Must be called before using the plugin.
    /// </summary>
    public static void SetZivraWebsocketUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("WebSocket URL cannot be null or empty.", nameof(url));
        _websocketUrl = url;
    }

    /// <summary>
    /// Sets both API and WebSocket URLs dynamically.
    /// </summary>
    public static void SetUrls(string apiUrl, string websocketUrl)
    {
        SetZivraApiUrl(apiUrl);
        SetZivraWebsocketUrl(websocketUrl);
    }

    public static string GetZivraApiUrl()
    {
        if (string.IsNullOrEmpty(_apiUrl))
            throw new InvalidOperationException(
                "API URL is not configured. Please provide 'backendApiUrl' when initializing ZivraClient."
            );
        return _apiUrl;
    }

    public static string GetZivraWebsocketUrl()
    {
        if (string.IsNullOrEmpty(_websocketUrl))
            throw new InvalidOperationException(
                "WebSocket URL is not configured. Please provide 'backendWebSocketUrl' when initializing ZivraClient."
            );
        return _websocketUrl;
    }
}