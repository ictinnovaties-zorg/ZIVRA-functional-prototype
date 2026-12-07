using Microsoft.AspNetCore.SignalR.Client;
using tester_app;
using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.DTO;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Models.Motion;

public enum Domain
{
    DEVELOPMENT,
    PRODUCTION
}


public class Program
{
    public const string DEVELOPMENT_WS_SIGNALR = "https://localhost:7149/ws";
    public const string DEVELOPMENT_WS_SHARP = "wss://localhost:7149/ws-sharp";

    public const string PRODUCTION_WS_SIGNALR = "https://zivra-backend-hebpere6fzhhanfc.northeurope-01.azurewebsites.net/ws";
    public const string PRODUCTION_WS_SHARP = "wss://zivra-backend-hebpere6fzhhanfc.northeurope-01.azurewebsites.net/ws-sharp";

    public static string ReadBvhHeaderFromFile(string filePath)
    {
        return File.ReadAllText(filePath);
    }

    static async Task Main(string[] args)
    {
        // Define the SignalR hub URL
        string wsSignalr = Program.DEVELOPMENT_WS_SIGNALR; // Use DEVELOPMENT or PRODUCTION as needed

        // Create a SignalR HubConnection
        HubConnection connection = new HubConnectionBuilder()
            .WithUrl(new Uri(wsSignalr))
            .WithAutomaticReconnect()
            .Build();

        connection.On<MotionDataDTO>("ReceiveLive", (motionData) =>
        {
            Console.WriteLine("Received live data from server:");
            Console.WriteLine($"BvhFrame: {string.Join(", ", motionData.BvhFrame)}");
            Console.WriteLine("Motion Results:");
            foreach (var result in motionData.Result)
            {
                Console.WriteLine($"  MotionType: {result.MotionType}, Value: {result.Value}");
                Console.WriteLine($"  BoneNames: {string.Join(", ", result.BoneNames)}");
            }
        });

        // Start the connection
        await connection.StartAsync();
        Console.WriteLine("Connected to SignalR hub.");

        // Define the Guid and MotionAnalysisConfig for testing
        Guid guid = Guid.Parse("941a964d-3597-469e-80e0-2866f1c3403c");
        var configs = new List<MotionAnalysisConfig>
        {
            new MotionAnalysisConfig
            {
                MotionType = "RangeOfMotion",
                Bones = new List<BoneMotionAnalysis>
                {
                    new BoneMotionAnalysis("L_Wrist", 'x'),
                }
            },
            new MotionAnalysisConfig
            {
                MotionType = "RangeOfMotion",
                Bones = new List<BoneMotionAnalysis>
                {
                    new BoneMotionAnalysis("R_Wrist", 'x'),
                }
            }
        };

        // Invoke the SubscribeToLive method
        try
        {
            await connection.InvokeAsync("SubscribeToLive", guid, configs);
            Console.WriteLine("SubscribeToLive invoked successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error invoking SubscribeToLive: {ex.Message}");
        }

        // Keep the connection alive to receive responses
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();

        // Stop the connection
        await connection.StopAsync();
        Console.WriteLine("Disconnected from SignalR hub.");
    }
}
