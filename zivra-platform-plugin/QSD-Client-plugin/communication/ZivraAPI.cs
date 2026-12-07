using System.Globalization;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using QSD_Client_plugin.Models.Dto;
using QSD_Client_plugin.Services;
using QSD_Client_plugin.Utils;
using static System.Net.WebRequestMethods;

namespace QSD_Client_plugin.communication;

public class ZivraApi<T>
{
    private readonly HttpClient _httpClient;

    public ZivraApi(string? apiUrl = null)
    {
        _httpClient = new HttpClient();

        string baseUrl = apiUrl ?? EnvironmentalVariablesUtils.GetZivraApiUrl();
        _httpClient.BaseAddress = new Uri(baseUrl);
    }

    public async Task<StartGameResponse> CallStartGameEndpoint(StartGameDTO startGameDTO, string JwtToken)
    {
        AddAuthorizationHeader(JwtToken);

        var jsonString = JsonConvert.SerializeObject(startGameDTO);
        var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("/api/GameSession/StartGame", content);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Error: {response.StatusCode} - {errorContent}");
        }

        response.EnsureSuccessStatusCode();
        var responseString = await response.Content.ReadAsStringAsync();

        responseString = responseString.Trim('"');

        var apiResponse = JsonConvert.DeserializeObject<StartGameResponse>(responseString);
        return apiResponse;
    }
    public async Task<GameDTO> GetGameById(int gameId, string JwtToken)
    {
        AddAuthorizationHeader(JwtToken);

        var response = await _httpClient.GetAsync($"/api/Game/GetGame/{gameId}");

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"Fout bij ophalen game (id={gameId}): {response.StatusCode}");
        }

        var json = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<GameDTO>(json);
    }


    public async Task<CreateBvhFile> CreateBvhFileEndpoint(string bvhFileHeaderString, float frameTime, int exerciseId, string JwtToken)
    {
        AddAuthorizationHeader(JwtToken);

        var bvhData = new
        {
            BvhFileHeader = bvhFileHeaderString,
            FrameTime = frameTime.ToString("0.000000", CultureInfo.InvariantCulture),
            ExerciseId = exerciseId
        };

        var jsonString = JsonConvert.SerializeObject(bvhData);
        var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
        Console.WriteLine(jsonString);

        var response = await _httpClient.PostAsync("/api/BvhFile/CreateBvhFileForExercise", content);
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(response.RequestMessage.ToString());
        }
        response.EnsureSuccessStatusCode();
        var responseString = await response.Content.ReadAsStringAsync();

        responseString = responseString.Trim('"');

        var apiResponse = JsonConvert.DeserializeObject<CreateBvhFile>(responseString);
        return apiResponse;

    }

    public async Task<string> LoginEndpoint(string email, string password)
    {
        try
        {
            var payload = new
            {
                email,
                password
            };

            var jsonString = JsonConvert.SerializeObject(payload);
            var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
            Console.WriteLine(jsonString);

            var response = await _httpClient.PostAsync("/api/Auth/login", content);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Login failed: {response.StatusCode} - {response.ReasonPhrase}");
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var loginResponse = JsonConvert.DeserializeObject<LoginResponse>(responseString);

            if (loginResponse == null || string.IsNullOrEmpty(loginResponse.Token))
            {
                throw new Exception("Login response does not contain a valid token.");
            }
            
            return loginResponse.Token;
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred during login: {ex.Message}");
        }
    }


    public async Task FinishGame(FinishGameDTO finishGameDTO, string JwtToken)
    {
        AddAuthorizationHeader(JwtToken);

        var jsonString = JsonConvert.SerializeObject(finishGameDTO);
        var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
        Console.WriteLine(jsonString);

        var response = await _httpClient.PostAsync("/api/GameSession/EndGame", content);
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();  // haal error body op
            throw new Exception($"API error {(int)response.StatusCode} {response.ReasonPhrase}: {errorContent}");
        }

        // als alles goed is
        var responseString = await response.Content.ReadAsStringAsync();
        responseString = responseString.Trim('"');
    }


    private void AddAuthorizationHeader(string JwtToken)
    {
        if (!string.IsNullOrEmpty(JwtToken))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", JwtToken);
        }
    }

    public class StartGameResponse
    {
        public int Id { get; set; }
    }

    public class CreateBvhFile
    {
        public Guid bvhId { get; set; }
    }


}