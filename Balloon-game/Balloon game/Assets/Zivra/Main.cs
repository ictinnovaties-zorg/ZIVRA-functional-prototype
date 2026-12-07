using QSD_Client_plugin.Enums;
using QSD_Client_plugin.Models.Dto;
using QSD_Client_plugin.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using System.IO;
using Newtonsoft.Json;
using System.Linq;
using System.Collections;

public class Main : MonoBehaviour
{
    [Header("References")]
    public ZivraClient zivraClient;
    [SerializeField] BVHRecorder bvhRecorder;

    // Object to hold the credentials loaded from JSON.
    private UserCredentials credentials;

    // The name of the file stored on the headset.
    private const string CONFIG_FILENAME = "user_config.json";

    // Fixed variable name (typo correction).
    FinishGameDTO finishGameDTO;
    StartGameDTO startGameDTO;

    // Timer to calculate the exact timestamp of events relative to the start.
    private float _startTime;

    // Dictionary now stores a list of GripEvent objects (Value + Time) instead of just integers.
    private Dictionary<string, List<GripEvent>> gripValues = new Dictionary<string, List<GripEvent>>();

    private Dictionary<KeyCode, string> keyToGrip = new Dictionary<KeyCode, string>
    {
        { KeyCode.P, "Pinch Grip" }, { KeyCode.B, "Big Grip" },
        { KeyCode.F, "Fist Grip" }, { KeyCode.L, "Palmar grip" },
        { KeyCode.O, "Pronation" }, { KeyCode.S, "Supination" }
    };

    void Start()
    {
        // 1. Try to load configuration from the headset storage (PersistentDataPath).
        if (!LoadConfigFromDisk())
        {
            // If loading fails, stop here to allow user to edit the file.
            Debug.LogWarning("Please configure the JSON file on the headset and restart the game.");
            return;
        }

        // 2. Initialize Grip Dictionaries with the new GripEvent type.
        gripValues["Pinch Grip"] = new List<GripEvent>();
        gripValues["Big Grip"] = new List<GripEvent>();
        gripValues["Fist Grip"] = new List<GripEvent>();
        gripValues["Palmar grip"] = new List<GripEvent>();
        gripValues["Pronation"] = new List<GripEvent>();
        gripValues["Supination"] = new List<GripEvent>();

        // 3. Setup Game DTO.
        startGameDTO = new StartGameDTO
        {
            GameId = 19,
            BodySite = "Hands",
            Device = "MetaQuest3",
            // Removed 'Code' property to prevent compilation errors.
            MetricDefinitions = new List<MetricDefinitionDTO>
            {
                new MetricDefinitionDTO { Name = "Pinch Grip", Type = MetricType.Events },
                new MetricDefinitionDTO { Name = "Big Grip", Type = MetricType.Events },
                new MetricDefinitionDTO { Name = "Fist Grip", Type = MetricType.Events },
                new MetricDefinitionDTO { Name = "Palmar grip", Type = MetricType.Events },
                new MetricDefinitionDTO { Name = "Pronation", Type = MetricType.Events },
                new MetricDefinitionDTO { Name = "Supination", Type = MetricType.Events },
                new MetricDefinitionDTO { Name = "Difficulty", Type = MetricType.String },
                new MetricDefinitionDTO { Name = "Balloons Popped", Type = MetricType.Integer },
            }
        };

        // Initialize ZivraClient with URLs from config.
        zivraClient = new ZivraClient(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Application.persistentDataPath,
            "https://zivra-backend.azurewebsites.net/",
            "wss://zivra-backend.azurewebsites.net/ws-sharp/"
        );

        // Start the game logic asynchronously.
        _ = StartGame();
    }

    /// <summary>
    /// Loads the JSON file from the persistent data path.
    /// </summary>
    /// <returns>True if loaded successfully, False if file was missing or invalid.</returns>
    bool LoadConfigFromDisk()
    {
        string path = Path.Combine(Application.persistentDataPath, CONFIG_FILENAME);
        Debug.Log($"Config file path: {path}");

        if (!File.Exists(path)) {
            // If the file does not exist, create a template for the user.
            Debug.Log("Config file not found. Creating a default template...");
            CreateDefaultConfigFile(path);
            return false;
        }

        try
        {
            // Read and deserialize the JSON.
            string jsonContent = File.ReadAllText(path);
            credentials = JsonConvert.DeserializeObject<UserCredentials>(jsonContent);

            // Basic validation.
            if (credentials == null || string.IsNullOrEmpty(credentials.email) || string.IsNullOrEmpty(credentials.password))
            {
                Debug.LogError("JSON file exists but email or password is missing/empty.");
                return false;
            }

            if (string.IsNullOrEmpty(credentials.backendApiUrl) || string.IsNullOrEmpty(credentials.backendWebSocketUrl))
            {
                Debug.LogError("Backend URLs are required in user_config.json.");
                return false;
            }

            Debug.Log($"Config loaded successfully for user: {credentials.email}");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error reading JSON file: {e.Message}");
            return false;
        }
    }

    /// <summary>
    /// Creates a dummy JSON file so the user knows the structure.
    /// </summary>
    void CreateDefaultConfigFile(string path)
    {
        UserCredentials defaultCreds = new UserCredentials
        {
            email = "Leon@ptient.com",
            password = "wornuujoveUNUJOVR573/",
            backendApiUrl = "https://zivra-backend.azurewebsites.net/",
            backendWebSocketUrl = "wss://zivra-backend.azurewebsites.net/ws-sharp/"
        };

        string json = JsonConvert.SerializeObject(defaultCreds, Formatting.Indented);
        File.WriteAllText(path, json);
        Debug.Log($"Default file created at: {path}. Please connect headset to PC to edit it.");
    }

    void Update()
    {
        // 1. Continuous Data Recording.
        if (bvhRecorder != null)
        {
            bvhRecorder.Record();
        }

        // 2. Simulation Input (Keyboard).
        foreach (var entry in keyToGrip)
        {
            if (Input.GetKeyDown(entry.Key))
            {
                string gripName = entry.Value;

                // Validate that the grip type exists in the dictionary.
                if (gripValues.ContainsKey(gripName))
                {
                    int simulatedValue = UnityEngine.Random.Range(0, 120);

                    // Calculate timestamp relative to game start.
                    float timestamp = Time.time - _startTime;

                    // Add the structured event (Value + Time).
                    gripValues[gripName].Add(new GripEvent(simulatedValue, timestamp));

                    Debug.Log($"Action: {gripName} | Value: {simulatedValue} | Time: {timestamp:F2}s");
                }
            }
        }
    }

    // Public methods triggered by UI or external events.
    // Updated to include timestamps.
    public void RegisterPinchGrip() => gripValues["Pinch Grip"].Add(new GripEvent(UnityEngine.Random.Range(0, 120), Time.time - _startTime));
    public void RegisterBigGrip() => gripValues["Big Grip"].Add(new GripEvent(UnityEngine.Random.Range(0, 120), Time.time - _startTime));
    public void RegisterFistGrip() => gripValues["Fist Grip"].Add(new GripEvent(UnityEngine.Random.Range(0, 120), Time.time - _startTime));

    async void OnApplicationQuit()
    {
        await FinishGame();
    }

    async Task FinishGame()
    {
        // Safety check.
        if (zivraClient == null || credentials == null) return;

        // Serialization will automatically convert List<GripEvent> to JSON string.
        finishGameDTO = new FinishGameDTO
        {
            ExerciseId = zivraClient.ExerciseId,
            GeneralScore = GameManager.instance != null ? GameManager.instance.score.ToString() : "0",
            Metrics = new List<GameMetricDTO>
            {
                new GameMetricDTO { MetricName = "Difficulty", MetricValue = "Hard" },
                new GameMetricDTO { MetricName = "Pinch Grip", MetricValue = JsonConvert.SerializeObject(gripValues["Pinch Grip"]) },
                new GameMetricDTO { MetricName = "Big Grip", MetricValue = JsonConvert.SerializeObject(gripValues["Big Grip"]) },
                new GameMetricDTO { MetricName = "Fist Grip", MetricValue = JsonConvert.SerializeObject(gripValues["Fist Grip"]) },
                new GameMetricDTO { MetricName = "Palmar grip", MetricValue = JsonConvert.SerializeObject(gripValues["Palmar grip"]) },
                new GameMetricDTO { MetricName = "Pronation", MetricValue = JsonConvert.SerializeObject(gripValues["Pronation"]) },
                new GameMetricDTO { MetricName = "Supination", MetricValue = JsonConvert.SerializeObject(gripValues["Supination"]) },
                new GameMetricDTO
                {
                    MetricName = "Balloons Popped",
                    MetricValue = GameManager.instance != null
                        ? GameManager.instance.score.ToString()
                        : "0"
                }
            },
        };

        await zivraClient.FinishGame(finishGameDTO);
    }

    async Task StartGame()
    {
        if (credentials == null) return;

        Debug.Log($"Attempting login with {credentials.email}...");

        await zivraClient.Login("Leon@ptient.com", "wornuujoveUNUJOVR573/");
        await zivraClient.StartGame(startGameDTO);

        // Initialize the timer immediately after the game session is confirmed.
        _startTime = Time.time;

        bvhRecorder.zivraClient = zivraClient;
        bvhRecorder.exerciseId = zivraClient.ExerciseId;

        await Task.Delay(5000);
        Debug.Log("Recording is about to start!");
        bvhRecorder.InitializeRecording();
        Debug.Log("Recording started!");
    }
}

// Data model for the JSON file.
[System.Serializable]
public class UserCredentials
{
    public string email;
    public string password;
    public string backendApiUrl;
    public string backendWebSocketUrl;
}

// New struct to handle value and timestamp together.
[System.Serializable]
public struct GripEvent
{
    public int value;
    public float time;

    public GripEvent(int v, float t)
    {
        value = v;
        time = t;
    }
}