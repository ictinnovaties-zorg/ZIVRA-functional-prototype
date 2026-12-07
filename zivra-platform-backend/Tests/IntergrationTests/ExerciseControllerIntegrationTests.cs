using System.Net.Http;
using System.Threading.Tasks;
using NUnit.Framework;
using ZivraPlatformAPI;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Text;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace Tests.IntergrationTests
{
    [TestFixture]
    public class ExerciseControllerIntegrationTests
    {
        private WebApplicationFactory<Program> _factory;
        private HttpClient _client;
        private string _jwtToken;

        [OneTimeSetUp]
        public async Task OneTimeSetUpAsync()
        {
            // Get the absolute path to the .env file
            var envFilePath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".env");
            if (File.Exists(envFilePath))
            {
                DotNetEnv.Env.Load(envFilePath);
                Console.WriteLine(".env file loaded successfully.");
            }
            else
            {
                Console.WriteLine($"Warning: .env file not found at {envFilePath}");
                throw new FileNotFoundException(".env file not found.", envFilePath);
            }

            // Check if JWT_KEY is loaded
            var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY");
            if (string.IsNullOrEmpty(jwtKey))
            {
                Console.WriteLine("Error: JWT_KEY is not set. Check your .env file.");
                throw new InvalidOperationException("JWT_KEY is not set.");
            }

            // Set up test server and client
            _factory = new WebApplicationFactory<Program>();
            _client = _factory.CreateClient();

            // Authenticate and get JWT
            _jwtToken = await AuthenticateAsync("therapeut@zivra.com", "Therapeut1!");
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            _client?.Dispose();
            _factory?.Dispose();
        }

        private async Task<string> AuthenticateAsync(string email, string password)
        {
            var loginPayload = new
            {
                Email = email,
                Password = password
            };

            var content = new StringContent(JsonConvert.SerializeObject(loginPayload), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/api/Auth/Login", content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            var tokenObject = JObject.Parse(responseJson);

            return tokenObject["token"]?.ToString()
                   ?? throw new InvalidOperationException("JWT token not found in login response.");
        }

        [Test]
        public async Task GetExerciseById_ShouldReturnSuccessAndContent()
        {
            // Arrange
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/Exercise/GetExerciseById/1");
            request.Headers.Add("Authorization", $"Bearer {_jwtToken}");


            // Act
            var response = await _client.SendAsync(request);

            // Assert
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.IsNotEmpty(content);
        }

        [Test]
        public async Task GetExerciseByIdObservationFormat_ShouldReturnSuccessAndContent()
        {
            // Arrange
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/Exercise/GetExerciseByIdObservationFormat/1");
            request.Headers.Add("Authorization", $"Bearer {_jwtToken}");

            // Act
            var response = await _client.SendAsync(request);

            // Assert
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.IsNotEmpty(content);
        }
    }
}

