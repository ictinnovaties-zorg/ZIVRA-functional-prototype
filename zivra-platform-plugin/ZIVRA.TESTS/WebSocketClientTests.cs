using Moq;
using QSD_Client_plugin.communication;
using QSD_Client_plugin.Utils;
using System.Net.WebSockets;
using System.Reflection;
using System.Text;

namespace ZIVRA.TESTS;

public class WebSocketClientTests
{
    private Guid clientId = Guid.NewGuid();
    private Guid gameId = Guid.NewGuid();
    
    private void SetupMockConfiguration(Dictionary<string, string> inMemorySettings)
    {
        // Use reflection to set the private field _configuration
        var field = typeof(EnvironmentalVariablesUtils).GetField("_configuration", BindingFlags.Static | BindingFlags.NonPublic);
        field?.SetValue(null, inMemorySettings);
    }

    [Fact]
    public void Given_UninitializedSingleton_When_Initializing_Then_InstanceShouldBeCreated()
    {
        var inMemorySettings = new Dictionary<string, string>
            {
                { "ZIVRA_BACKEND_WEBSOCKET_URL", "https://api.zivra.com" }
            };
        SetupMockConfiguration(inMemorySettings);
        var instance = WebSocketClient.GetInstance(gameId, clientId);
        Assert.NotNull(instance);
    }

    [Fact]
    public void Given_InitializedSingleton_When_RetrievingInstance_Then_ShouldReturnSameInstance()
    {
        var inMemorySettings = new Dictionary<string, string>
            {
                { "ZIVRA_BACKEND_WEBSOCKET_URL", "https://api.zivra.com" }
            }; Guid gameId = Guid.NewGuid();
        
        SetupMockConfiguration(inMemorySettings);
        var instance1 = WebSocketClient.GetInstance(gameId, clientId);
        var instance2 = WebSocketClient.GetInstance(gameId, clientId);
        Assert.Same(instance1, instance2);
    }

    [Fact]
    public void Given_MultipleThreads_When_Initializing_Then_ShouldReturnSameInstance()
    {
        var inMemorySettings = new Dictionary<string, string>
            {
                { "ZIVRA_BACKEND_WEBSOCKET_URL", "https://api.zivra.com" }
            };

        WebSocketClient? instance1 = null;
        WebSocketClient? instance2 = null;

        var thread1 = new Thread(() => instance1 = WebSocketClient.GetInstance(gameId, clientId));
        var thread2 = new Thread(() => instance2 = WebSocketClient.GetInstance(gameId, clientId));

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();

        Assert.Same(instance1, instance2);
    }

    [Fact]
    public async void When_No_Connection_Exception_Is_Thrown()
    {
        var inMemorySettings = new Dictionary<string, string>
            {
                { "ZIVRA_BACKEND_WEBSOCKET_URL", "ws://localhost:5000" }
            };

        SetupMockConfiguration(inMemorySettings);
        var instance = WebSocketClient.GetInstance(gameId, clientId);
        Assert.Throws<System.ArgumentException>(() => instance.Connect());

    }

}