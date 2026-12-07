using System;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Models.Enum;
using ZivraPlatformAPI.Presentation.V1.Hubs.Contracts.Events;
using ZivraPlatformAPI.Presentation.V1.Requests;
using ZivraPlatformAPI.Repositories;

namespace Tests.IntegrationTests;

[TestFixture]
public class SessionEventsHubIntegrationTests
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    private const string TestPatientEmail = "integration-patient@zivra.test";
    private const string TestPatientPassword = "Patient1!";
    private const string TestTherapistEmail = "integration-therapist@zivra.test";
    private const string TestTherapistPassword = "Therapist1!";

    [SetUp]
    public void Setup()
    {
        LoadEnvironmentVariables();
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
        SeedDatabaseAsync(_factory.Services).GetAwaiter().GetResult();
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Test]
    public async Task StartGame_Should_Send_SessionStarted_Event()
    {
        // Arrange
        var jwt = await GetJwtTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);

        var tcs = new TaskCompletionSource<object>();
        var connection = CreateHubConnection(jwt);

        connection.On<SessionStartedEventV1>("SessionStarted", evt =>
        {
            Assert.That(evt.AffectedSide, Is.Not.Null);
            tcs.TrySetResult(evt);
        });

        await connection.StartAsync();

        // Act
        var startResponse = await _client.PostAsJsonAsync("/api/GameSession/StartGame", new
        {
            gameid = 1
        });
        startResponse.EnsureSuccessStatusCode();

        // Assert
        var completed = await Task.WhenAny(tcs.Task, Task.Delay(5000));

        Assert.That(completed, Is.EqualTo(tcs.Task), "SessionStarted event not received");

        await connection.DisposeAsync();
    }

    [Test]
    public async Task EndGame_Should_Send_SessionStopped_Event()
    {
        // Arrange
        var jwt = await GetJwtTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);

        var exerciseId = await StartGameSessionAsync();

        var tcs = new TaskCompletionSource<bool>();
        var connection = CreateHubConnection(jwt);

        connection.On<SessionStoppedEventV1>("SessionStopped", _ =>
        {
            tcs.TrySetResult(true);
        });

        await connection.StartAsync();

        // Act
        var endResponse = await _client.PostAsJsonAsync("/api/GameSession/EndGame", new
        {
            ExerciseId = exerciseId,
            GeneralScore = "100",
            Metrics = new List<GameMetricValueV1>
            {
                new GameMetricValueV1 { MetricName = "Test Metric", MetricValue = "42" }
            }
        });
        endResponse.EnsureSuccessStatusCode();

        // Assert
        var completed = await Task.WhenAny(tcs.Task, Task.Delay(5000));

        Assert.That(completed, Is.EqualTo(tcs.Task), "SessionStopped event not received");

        await connection.DisposeAsync();
    }

    [Test]
    public void Hub_Should_Reject_Unauthenticated_Connection()
    {
        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(_client.BaseAddress!, "RealTime/v1/SessionEvents"), options =>
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
                options.Transports = HttpTransportType.LongPolling;
            })
            .Build();

        Assert.ThrowsAsync<HttpRequestException>(async () =>
        {
            await connection.StartAsync();
        });
    }



    private HubConnection CreateHubConnection(string jwt)
    {
        return new HubConnectionBuilder()
            .WithUrl(
                new Uri(_client.BaseAddress!, "RealTime/v1/SessionEvents"),
                options =>
                {
                    options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
                    options.Transports = HttpTransportType.LongPolling;
                    options.AccessTokenProvider = () =>
                        Task.FromResult(jwt);
                })
            .Build();
    }

    private static void LoadEnvironmentVariables()
    {
        if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("JWT_KEY")))
            return;

        var envFile = Path.Combine(AppContext.BaseDirectory, ".env");
        if (!File.Exists(envFile))
            return;

        foreach (var line in File.ReadAllLines(envFile))
        {
            var trimmed = line.Trim();
            if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("#"))
                continue;

            var index = trimmed.IndexOf('=');
            if (index <= 0)
                continue;

            var key = trimmed[..index].Trim();
            var value = trimmed[(index + 1)..].Trim();
            if (!string.IsNullOrEmpty(key) && Environment.GetEnvironmentVariable(key) == null)
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }
    }

    private async Task<string> GetJwtTokenAsync()
    {
        var loginPayload = new
        {
            Email = TestPatientEmail,
            Password = TestPatientPassword
        };

        var response = await _client.PostAsJsonAsync("/api/Auth/Login", loginPayload);
        var content = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Login failed ({response.StatusCode}): {content}");
        }

        var json = JsonSerializer.Deserialize<JsonElement>(content);
        if (json.ValueKind == JsonValueKind.Object)
        {
            if (json.TryGetProperty("Token", out var tokenElement) || json.TryGetProperty("token", out tokenElement))
            {
                return tokenElement.GetString() ?? throw new InvalidOperationException("JWT token is null.");
            }
        }

        throw new InvalidOperationException($"JWT not returned in login response: {content}");
    }

    private async Task<int> StartGameSessionAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/GameSession/StartGame", new { gameid = 1 });
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        if (json.ValueKind == JsonValueKind.Object &&
            (json.TryGetProperty("Id", out var idElement) || json.TryGetProperty("id", out idElement)))
        {
            return idElement.GetInt32();
        }

        throw new InvalidOperationException($"Unexpected StartGame response: {await response.Content.ReadAsStringAsync()}");
    }

    private static async Task SeedDatabaseAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var db = scopedServices.GetRequiredService<ApplicationDbContext>();
        var userManager = scopedServices.GetRequiredService<UserManager<User>>();
        var roleManager = scopedServices.GetRequiredService<RoleManager<IdentityRole>>();

        var roles = new[] { "Patient", "Therapist" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var therapist = await userManager.FindByEmailAsync(TestTherapistEmail);
        if (therapist == null)
        {
            therapist = new User
            {
                Email = TestTherapistEmail,
                UserName = TestTherapistEmail,
                FirstName = "Integration",
                LastName = "Therapist"
            };
            await userManager.CreateAsync(therapist, TestTherapistPassword);
            await userManager.AddToRoleAsync(therapist, "Therapist");
        }

        var patient = await userManager.FindByEmailAsync(TestPatientEmail);
        if (patient == null)
        {
            patient = new User
            {
                Email = TestPatientEmail,
                UserName = TestPatientEmail,
                FirstName = "Integration",
                LastName = "Patient",
                Therapist = therapist
            };
            await userManager.CreateAsync(patient, TestPatientPassword);
            await userManager.AddToRoleAsync(patient, "Patient");
            db.Users.Update(patient);
            await db.SaveChangesAsync();
        }
        else if (patient.TherapistId == null)
        {
            patient.Therapist = therapist;
            db.Users.Update(patient);
            await db.SaveChangesAsync();
        }

        if (!db.Game.Any(g => g.Id == 1))
        {
            db.Game.Add(new Game
            {
                Id = 1,
                Name = "Test Game",
                Publisher = "Test Publisher",
                Status = GameStatus.Approved,
                LowReferenceValue = "1",
                HighReferenceValue = "2",
                LowReferenceValueUnit = "unit",
                HighReferenceValueUnit = "unit"
            });
            await db.SaveChangesAsync();
        }
    }
}
