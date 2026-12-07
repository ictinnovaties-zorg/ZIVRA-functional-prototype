using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.DTO;
using ZivraPlatformAPI.Models.DTO.Game;

namespace tester_app
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<int> StartGameAsync(StartGameDTO game)
        {
            var response = await _httpClient.PostAsJsonAsync("api/GameSession/StartGame", game);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<int>();
            return result;
        }
        public async Task<int> EndGameAsync(EndGameDTO game)
        {
            var response = await _httpClient.PostAsJsonAsync("api/GameSession/EndGame", game);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<int>();
            return result;
        }

    }
}
