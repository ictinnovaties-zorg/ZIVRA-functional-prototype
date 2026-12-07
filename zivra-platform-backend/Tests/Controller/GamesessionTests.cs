using Hl7.Fhir.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Newtonsoft.Json.Linq;
using System.Security.Claims;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Models.DTO.Compensation;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Models.Enum;
using ZivraPlatformAPI.Presentation.V1.Controllers;
using ZivraPlatformAPI.Presentation.V1.Requests;
using ZivraPlatformAPI.Presentation.V1.Responses;
using ZivraPlatformAPI.Presentation.V1.Hubs;
using ZivraPlatformAPI.Repositories;
using Microsoft.AspNetCore.SignalR;
using ZivraPlatformAPI.Models.DTO.Compensation;
using ZivraPlatformAPI.Presentation.V1.Hubs.Contracts;
using ZivraPlatformAPI.Presentation.V1.Hubs.Contracts.Events;

namespace Tests.Unit.Controller;

[TestFixture]
public class GamesessionTests
{
    private ApplicationDbContext _context;
    private GameSessionController _controller;
    private Mock<UserManager<User>> _userManager;
    private ExerciseManager _exerciseManager;
    private GameMetricManager _gameMetricManager;
    private GameManager _gameManager;
    private ILogger<GameSessionController> _logger;
    private Mock<IHubContext<SesssionEventsHubV1, ISessionClient>> _sessionHub;
    private Mock<IHubClients<ISessionClient>> _clients;
    private Mock<ISessionClient> _clientProxy;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("GamesessionTestsDatabase")
            .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _context = new ApplicationDbContext(options);
        SeedData();

        var users = _context.User.AsQueryable();
        var mockUserStore = new Mock<IUserStore<User>>();
        _userManager = new Mock<UserManager<User>>(
            mockUserStore.Object, null, null, null, null, null, null, null, null);

        _userManager.Setup(u => u.Users).Returns(users);

        _exerciseManager = new ExerciseManager(_context);
        _gameMetricManager = new GameMetricManager(_context, _exerciseManager);

        _sessionHub = new Mock<IHubContext<SesssionEventsHubV1, ISessionClient>>();
        _clients = new Mock<IHubClients<ISessionClient>>();
        _clientProxy = new Mock<ISessionClient>();

        _sessionHub.Setup(x => x.Clients).Returns(_clients.Object);

        _clients
            .Setup(x => x.User(It.IsAny<string>()))
            .Returns(_clientProxy.Object);

        _clientProxy
            .Setup(x => x.SessionStarted(It.IsAny<SessionStartedEventV1>()))
            .Returns(Task.CompletedTask);

        _clientProxy
            .Setup(x => x.SessionStopped(It.IsAny<SessionStoppedEventV1>()))
            .Returns(Task.CompletedTask);

        var loggerFactory = new LoggerFactory();
        var gameLogger = loggerFactory.CreateLogger<GameManager>();

        _gameManager = new GameManager(_context, gameLogger);
        _logger = new LoggerFactory().CreateLogger<GameSessionController>();
        _controller = new GameSessionController(
            _userManager.Object,
            _context,
            _gameMetricManager,
            _logger,
            new MemoryCache(new MemoryCacheOptions()),
            new SessionManager(_context),
            _exerciseManager,
            _gameManager,
            _sessionHub.Object
        );
    }

    [Test]
    public async Task StartGame_ShouldReturnExerciseId_WhenApprovedGameStarts()
    {
        // Arrange
        var startGameDto = new StartGameRequestV1
        {
            gameid = 1, // Approved game from seed
            GameName = "TestGame",
            Publisher = "TestPublisher",
            Category = "TestCategory",
            Code = "TestCode",
            Device = "TestDevice",
            BodySite = "TestBodySite",
            LowReferenceValue = "10",
            LowReferenceValueUnit = "ms",
            HighReferenceValue = "100",
            HighReferenceValueUnit = "ms",
            MetricDefinitions = new List<MetricDefinitionRequestV1>()
        };

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, "Patient")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        // Act
        var result = await _controller.StartGame(startGameDto);

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);

        // Correct way to handle the anonymous type response
        var responseValue = okResult.Value;
        var idProperty = responseValue.GetType().GetProperty("Id");
        Assert.That(idProperty, Is.Not.Null, "Response should contain Id property");

        var exerciseId = (int)idProperty.GetValue(responseValue);
        Assert.That(exerciseId, Is.GreaterThan(0), "Exercise ID should be valid");

        _clientProxy.Verify(
            x => x.SessionStarted(It.Is<SessionStartedEventV1>(e => e.AffectedSide == "left")),
            Times.Once
        );
    }

    [Test]
    public async Task StartGame_ShouldDefaultAffectedSideToBoth_WhenAffectedSideIsEmpty()
    {
        // Arrange
        var startGameDto = new StartGameRequestV1
        {
            gameid = 1,
            GameName = "TestGame",
            Publisher = "TestPublisher",
            Category = "TestCategory",
            Code = "TestCode",
            Device = "TestDevice",
            BodySite = "TestBodySite",
            LowReferenceValue = "10",
            LowReferenceValueUnit = "ms",
            HighReferenceValue = "100",
            HighReferenceValueUnit = "ms",
            MetricDefinitions = new List<MetricDefinitionRequestV1>()
        };

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"), // Patient 1
            new Claim(ClaimTypes.Role, "Patient")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var settings = await _context.PatientSettings.Include(p => p.AffectedSide).FirstAsync();
        settings.AffectedSide.Side = "";
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.StartGame(startGameDto);

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);

        _clientProxy.Verify(
            x => x.SessionStarted(It.Is<SessionStartedEventV1>(e => e.AffectedSide == "both")),
            Times.Once
        );

        settings.AffectedSide.Side = "left";
        await _context.SaveChangesAsync();
    }

    [Test]
    public async Task StartGame_ShouldCreateNewGameWithPendingStatus_WhenGameDoesNotExist()
    {
        // Arrange
        var startGameDto = new StartGameRequestV1
        {
            gameid = 99, // Non-existent game
            GameName = "NewGame",
            Publisher = "NewPublisher",
            Category = "NewCategory",
            Code = "NewCode",
            Device = "NewDevice",
            BodySite = "NewBodySite",
            LowReferenceValue = "5",
            LowReferenceValueUnit = "s",
            HighReferenceValue = "50",
            HighReferenceValueUnit = "s",
            MetricDefinitions = new List<MetricDefinitionRequestV1>
            {
                new MetricDefinitionRequestV1
                    { Name = "ReactionTime", Type = ZivraPlatformAPI.Presentation.V1.Requests.MetricTypeV1.Decimal }
            }
        };

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, "Patient")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        // Act
        var result = await _controller.StartGame(startGameDto);



        // Assert
        var badRequestResult = result.Result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value.ToString(), Contains.Substring("Game does not exist"));

        var createdGame = await _context.Game.FirstOrDefaultAsync(g => g.Name == "NewGame");
        Assert.That(createdGame, Is.Not.Null);
        Assert.That(createdGame.Status, Is.EqualTo(GameStatus.Pending));
    }

    [Test]
    public async Task StartGame_ShouldRejectSession_WhenGameIsPending()
    {
        // Arrange - Create a pending game
        var pendingGame = new Game
        {
            Id = 3,
            Name = "PendingGame",
            Publisher = "PendingPublisher",
            Status = GameStatus.Pending,
            LowReferenceValue = "10",
            LowReferenceValueUnit = "ms",
            HighReferenceValue = "100",
            HighReferenceValueUnit = "ms"
        };
        _context.Game.Add(pendingGame);
        await _context.SaveChangesAsync();

        var startGameDto = new ZivraPlatformAPI.Presentation.V1.Requests.StartGameRequestV1
        {
            gameid = 3,
            GameName = "PendingGame",
            Publisher = "PendingPublisher",
            Category = "TestCategory",
            Code = "TestCode",
            Device = "TestDevice",
            BodySite = "TestBodySite"
        };

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, "Patient")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        // Act
        var result = await _controller.StartGame(startGameDto);

        // Assert
        var badRequestResult = result.Result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value.ToString(), Contains.Substring("pending approval"));
    }

    [Test]
    public async Task StartGame_ShouldRejectSession_WhenGameIsRejected()
    {
        // Arrange - Create a rejected game
        var rejectedGame = new Game
        {
            Id = 4,
            Name = "RejectedGame",
            Publisher = "RejectedPublisher",
            Status = GameStatus.Rejected,
            LowReferenceValue = "10",
            LowReferenceValueUnit = "ms",
            HighReferenceValue = "100",
            HighReferenceValueUnit = "ms"
        };
        _context.Game.Add(rejectedGame);
        await _context.SaveChangesAsync();

        var startGameDto = new StartGameRequestV1
        {
            gameid = 4,
            GameName = "RejectedGame",
            Publisher = "RejectedPublisher",
            Category = "TestCategory",
            Code = "TestCode",
            Device = "TestDevice",
            BodySite = "TestBodySite"
        };

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, "Patient")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        // Act
        var result = await _controller.StartGame(startGameDto);

        // Assert
        var badRequestResult = result.Result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value.ToString(), Contains.Substring("rejected"));
    }

    [Test]
    public async Task EndGame_ShouldUpdateExerciseAndAddMetrics_WhenCalledSuccessfully()
    {
        // Arrange
        var endGameDto = new EndGameRequestV1
        {
            ExerciseId = 4,
            GeneralScore = "85",
            Metrics = new List<GameMetricValueV1>
            {
                new GameMetricValueV1 { MetricName = "Accuracy", MetricValue = "90" },
                new GameMetricValueV1 { MetricName = "Speed", MetricValue = "80" }
            }
        };

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        // Act
        var result = await _controller.EndGame(endGameDto);

        // Assert
        Assert.That(result, Is.InstanceOf<OkResult>());

        var updatedExercise = await _context.Exercise
            .Include(e => e.Metrics)
            .FirstOrDefaultAsync(e => e.Id == 4);

        Assert.Multiple(() =>
        {
            Assert.That(updatedExercise, Is.Not.Null);
            Assert.That(updatedExercise.Status, Is.EqualTo(ObservationStatus.Final));
            Assert.That(updatedExercise.GeneralScore, Is.EqualTo("85"));
            Assert.That(updatedExercise.EndDateTime, Is.Not.Null);

            var metrics = updatedExercise.Metrics.ToList();
            Assert.That(metrics.Count, Is.EqualTo(2));
            Assert.That(metrics.Any(m => m.Metric.Name == "Accuracy" && m.Value == "90"), Is.True);
            Assert.That(metrics.Any(m => m.Metric.Name == "Speed" && m.Value == "80"), Is.True);
        });
    }

    [Test]
    public async Task AddGameMetricValue_ShouldCreateMetric_WhenItDoesNotExist()
    {
        var sessionId = 4;
        var exercise = await _context.Exercise
            .Include(e => e.Metrics)
            .ThenInclude(m => m.Metric)
            .Include(e => e.Session)
            .ThenInclude(s => s.Game)
            .ThenInclude(g => g.MetricDefinitions)
            .FirstAsync(e => e.Id == 4);

        Assert.That(exercise.Metrics.Any(m => m.Metric.Name == "Speed"), Is.False);
        var dto = new GameMetricValueDto
        {
            MetricName = "Speed",
            Value = "150"
        };
        var result = await _controller.AddGameMetricValue(sessionId, dto);
        Assert.That(result, Is.InstanceOf<OkResult>());
        var updatedExercise = await _context.Exercise
            .Include(e => e.Metrics)
            .ThenInclude(m => m.Metric)
            .FirstAsync(e => e.Id == 4);

        var metric = updatedExercise.Metrics.FirstOrDefault(m => m.Metric.Name == "Speed");
        Assert.That(metric, Is.Not.Null);
        Assert.That(metric!.Value, Is.EqualTo(dto.Value));
    }

    [Test]
    public async Task AddGameMetricValue_ShouldOverwrite_WhenMetricAlreadyExists()
    {
        var sessionId = 4;

        var exercise = await _context.Exercise
            .Include(e => e.Session)
            .ThenInclude(s => s.Game)
            .ThenInclude(g => g.MetricDefinitions)
            .Include(e => e.Metrics)
            .ThenInclude(m => m.Metric)
            .FirstAsync(e => e.Id == 4);

        var accDef = exercise.Session.Game.MetricDefinitions.First(d => d.Name == "Accuracy");

        var existing = new GameMetricValue
        {
            Exercise = exercise,
            Metric = accDef,
            Value = "10"
        };
        _context.GameMetricValue.Add(existing);
        await _context.SaveChangesAsync();

        var dto = new GameMetricValueDto
        {
            MetricName = "Accuracy",
            Value = "99"
        };

        var result = await _controller.AddGameMetricValue(sessionId, dto);

        Assert.That(result, Is.InstanceOf<OkResult>());

        var updated = await _context.GameMetricValue
            .Include(m => m.Metric)
            .Where(m => m.Exercise.Id == exercise.Id && m.Metric.Name == "Accuracy")
            .SingleAsync();

        Assert.That(updated.Value, Is.EqualTo("99"));
    }

    [Test]
    public void AddGameMetricValue_ShouldThrow_WhenMetricDefinitionNotFound()
    {
        var sessionId = 4;

        var dto = new GameMetricValueDto
        {
            MetricName = "DoesNotExist",
            Value = "[]"
        };

        var ex = Assert.ThrowsAsync<Exception>(() => _controller.AddGameMetricValue(sessionId, dto));
        Assert.That(ex!.Message, Does.Contain("Metric with name").IgnoreCase);
    }

    [Test]
    public void AddGameMetricValue_ShouldThrow_WhenNoExercisesFoundForSession()
    {
        var nonExistingSessionId = 9999;

        var dto = new GameMetricValueDto
        {
            MetricName = "Compensation",
            Value = "[]"
        };

        var ex = Assert.ThrowsAsync<Exception>(() => _controller.AddGameMetricValue(nonExistingSessionId, dto));
        Assert.That(ex!.Message, Does.Contain("No exercises found for session").IgnoreCase);
    }

  [Test]
    public async Task AddCompensationValueAsync_ShouldAddCompensation_WhenValidDataProvided()
    {
        // Arrange
        var sessionId = 4;
        var newCompensation = new AddCompensationValueDTO
        {
            Bodypart = "Right shoulder",
            CompensationType = "Shoulder elevation",
            StartDateTime = DateTime.UtcNow,
            EndDateTime = DateTime.UtcNow.AddSeconds(10),
            Note = "Test compensation note"
        };

        // Act
        await _gameMetricManager.AddCompensationValueAsync(sessionId, newCompensation);

        // Assert
        var savedValue = await _context.CompensationValue
            .Include(cv => cv.GameMetricValue)
            .ThenInclude(gmv => gmv.Metric)
            .Include(cv => cv.Bodypart)
            .Include(cv => cv.CompensationType)
            .FirstOrDefaultAsync(cv => cv.Note == "Test compensation note");

        Assert.That(savedValue, Is.Not.Null);
        Assert.That(savedValue.Bodypart.Name, Is.EqualTo("Right shoulder"));
        Assert.That(savedValue.CompensationType.Type, Is.EqualTo("Shoulder elevation"));
        Assert.That(savedValue.GameMetricValue.Metric.Name, Is.EqualTo("Compensation"));
    }

    [Test]
    public void AddCompensationValueAsync_ShouldThrowException_WhenBodypartUnknown()
    {
        // Arrange
        var sessionId = 4;
        var newCompensation = new AddCompensationValueDTO
        {
            Bodypart = "Unknown Bodypart",
            CompensationType = "Shoulder elevation",
            StartDateTime = DateTime.UtcNow,
            EndDateTime = DateTime.UtcNow.AddSeconds(10)
        };

        // Act & Assert
        var ex = Assert.ThrowsAsync<ArgumentException>(() =>
            _gameMetricManager.AddCompensationValueAsync(sessionId, newCompensation));
        Assert.That(ex.Message, Does.Contain("Unknown bodypart"));
    }

    [Test]
    public async Task GetCompensationOptionsAsync_ShouldReturnSeededOptions()
    {
        // Act
        var result = await _gameMetricManager.GetCompensationOptionsAsync();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Bodyparts, Has.Count.EqualTo(2));
        Assert.That(result.Bodyparts, Contains.Item("Right shoulder"));
        Assert.That(result.CompensationTypes, Has.Count.EqualTo(1));
        Assert.That(result.CompensationTypes, Contains.Item("Shoulder elevation"));
    }

    [Test]
    public async Task GetCompensationValuesBySessionIdAsync_ShouldReturnValues_WhenTheyExist()
    {
        // Arrange
        var sessionId = 4;
        var newCompensation = new AddCompensationValueDTO
        {
            Bodypart = "Left shoulder",
            CompensationType = "Shoulder elevation",
            StartDateTime = DateTime.UtcNow,
            EndDateTime = DateTime.UtcNow.AddSeconds(5)
        };
        await _gameMetricManager.AddCompensationValueAsync(sessionId, newCompensation);

        // Act
        var values = await _gameMetricManager.GetCompensationValuesBySessionIdAsync(sessionId);

        // Assert
        Assert.That(values, Is.Not.Null);
        Assert.That(values, Is.Not.Empty);
        Assert.That(values.First().Bodypart.Name, Is.EqualTo("Left shoulder"));
    }

    [Test]
    public async Task UpdateCompensationValueAsync_ShouldUpdateSuccessfully()
    {
        // Arrange
        var sessionId = 4;
        await _gameMetricManager.AddCompensationValueAsync(sessionId, new AddCompensationValueDTO
        {
            Bodypart = "Left shoulder",
            CompensationType = "Shoulder elevation",
            StartDateTime = DateTime.UtcNow,
            EndDateTime = DateTime.UtcNow.AddSeconds(5)
        });

        var createdId = (await _context.CompensationValue.FirstAsync()).Id;

        var updateDto = new UpdateCompensationValueDTO
        {
            Bodypart = "Right shoulder",
            Note = "Updated Note"
        };

        // Act
        await _gameMetricManager.UpdateCompensationValueAsync(createdId, updateDto);

        // Assert
        var updated = await _context.CompensationValue
            .Include(cv => cv.Bodypart)
            .FirstAsync(cv => cv.Id == createdId);

        Assert.That(updated.Bodypart.Name, Is.EqualTo("Right shoulder"));
        Assert.That(updated.Note, Is.EqualTo("Updated Note"));
    }

    [Test]
    public async Task DeleteCompensationValue_ShouldRemoveEntity_WhenItExists()
    {
        // Arrange
        var sessionId = 4;
        await _gameMetricManager.AddCompensationValueAsync(sessionId, new AddCompensationValueDTO
        {
            Bodypart = "Left shoulder",
            CompensationType = "Shoulder elevation",
            StartDateTime = DateTime.UtcNow,
            EndDateTime = DateTime.UtcNow.AddSeconds(5)
        });

        var createdId = (await _context.CompensationValue.FirstAsync()).Id;

        // Act
        var result = await _gameMetricManager.DeleteCompensationValue(createdId);

        // Assert
        Assert.That(result, Is.True);
        var exists = await _context.CompensationValue.AnyAsync(cv => cv.Id == createdId);
        Assert.That(exists, Is.False);
    }


     [Test]
    public async Task SubmitCompensationValuesForSession_ShouldReturnUnauthorized_WhenUserIdMissing()
    {
        // Arrange
        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Role, "Patient")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var request = new SubmitCompensationValuesForLastSessionRequestV1
        {
            CompensationValues = new List<CompensationValueV1>()
        };

        // Act
        var result = await _controller.SubmitCompensationValuesForSession(request);

        // Assert
        var unauthorized = result.Result as UnauthorizedObjectResult;
        Assert.That(unauthorized, Is.Not.Null);

        var problem = unauthorized!.Value as ProblemDetails;
        Assert.That(problem, Is.Not.Null);
        Assert.That(problem!.Status, Is.EqualTo(401));
        Assert.That(problem.Title, Is.EqualTo("Unauthorized"));
    }

    [Test]
    public async Task SubmitCompensationValuesForSession_ShouldReturnNotFound_WhenNoSessionExists()
    {
        // Arrange
        _context.Session.RemoveRange(_context.Session);
        await _context.SaveChangesAsync();

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, "Patient")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var request = new SubmitCompensationValuesForLastSessionRequestV1
        {
            CompensationValues = new List<CompensationValueV1>()
        };

        // Act
        var result = await _controller.SubmitCompensationValuesForSession(request);

        // Assert
        var notFound = result.Result as NotFoundObjectResult;
        Assert.That(notFound, Is.Not.Null);

        var problem = notFound!.Value as ProblemDetails;
        Assert.That(problem!.Status, Is.EqualTo(404));
        Assert.That(problem.Title, Is.EqualTo("No Active Session"));
    }

    [Test]
    public async Task SubmitCompensationValuesForSession_ShouldReturnBadRequest_WhenLatestSessionNotCompleted()
    {
        // Seed session is already incomplete by default
        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, "Patient")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var request = new SubmitCompensationValuesForLastSessionRequestV1
        {
            CompensationValues = new List<CompensationValueV1>()
        };

        // Act
        var result = await _controller.SubmitCompensationValuesForSession(request);

        // Assert
        var badRequest = result.Result as BadRequestObjectResult;
        Assert.That(badRequest, Is.Not.Null);

        var problem = badRequest!.Value as ProblemDetails;
        Assert.That(problem, Is.Not.Null);
        Assert.That(problem!.Status, Is.EqualTo(400));
        Assert.That(problem.Title, Is.EqualTo("Session Not Completed"));
    }

    [Test]
    public async Task SubmitCompensationValuesForSession_ShouldReturnOk_WhenSessionCompleted_AndCompensationValuesSaved()
    {
        // Arrange
        var exercise = await _context.Exercise.FirstAsync(e => e.Id == 4);
        exercise.EndDateTime = DateTime.UtcNow;
        exercise.Status = ObservationStatus.Final;
        await _context.SaveChangesAsync();

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, "Patient")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var request = new SubmitCompensationValuesForLastSessionRequestV1
        {
            CompensationValues = new List<CompensationValueV1>
            {
                new CompensationValueV1
                {
                    BodyPart = "right shoulder",
                    CompensationType = "shoulder elevation",
                    StartDateTime = DateTime.UtcNow.AddSeconds(-30),
                    EndDateTime = DateTime.UtcNow,
                    Note = ""
                },
                new CompensationValueV1
                {
                    BodyPart = "left shoulder",
                    CompensationType = "shoulder elevation",
                    StartDateTime = DateTime.UtcNow.AddSeconds(-60),
                    EndDateTime = DateTime.UtcNow.AddSeconds(-30),
                    Note = ""
                }
            }
        };

        // Act
        var result = await _controller.SubmitCompensationValuesForSession(request);

        // Assert
        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);

        var response = ok!.Value as SubmitCompensationValuesForLastSessionResponseV1;
        Assert.That(response, Is.Not.Null);
        Assert.That(response!.CompensationValuesAdded, Is.EqualTo(2));
    }

    [Test]
    public async Task SubmitCompensationValuesForSession_ShouldReturnOk_WhenCompletedSession_AndNoValuesProvided()
    {
        // Arrange
        var exercise = await _context.Exercise.FirstAsync(e => e.Id == 4);
        exercise.EndDateTime = DateTime.UtcNow;
        exercise.Status = ObservationStatus.Final;
        await _context.SaveChangesAsync();

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, "Patient")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var request = new SubmitCompensationValuesForLastSessionRequestV1
        {
            CompensationValues = null
        };

        // Act
        var result = await _controller.SubmitCompensationValuesForSession(request);

        // Assert
        var ok = result.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);

        var response = ok!.Value as SubmitCompensationValuesForLastSessionResponseV1;
        Assert.That(response, Is.Not.Null);
        Assert.That(response!.CompensationValuesAdded, Is.EqualTo(0));
    }

    [Test]
    public async Task SubmitCompensationValuesForSession_ShouldReturnBadRequest_WhenCompensationAlreadyExists()
    {
        // Arrange
        var exercise = await _context.Exercise
            .Include(e => e.Metrics)
            .ThenInclude(m => m.Metric)
            .FirstAsync(e => e.Id == 4);

        // seed existing compensation metric
        var compensationMetric = _context.GameMetricDefinition
            .First(m => m.Name == "Compensation");

        var existingMetricValue = new GameMetricValue
        {
            Exercise = exercise,
            Metric = compensationMetric,
            Value = "[]"
        };

        _context.GameMetricValue.Add(existingMetricValue);
        await _context.SaveChangesAsync();

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, "Patient")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var request = new SubmitCompensationValuesForLastSessionRequestV1
        {
            CompensationValues = new List<CompensationValueV1>
            {
                new CompensationValueV1
                {
                    BodyPart = "left shoulder",
                    CompensationType = "shoulder elevation",
                    StartDateTime = DateTime.UtcNow.AddSeconds(-10),
                    EndDateTime = DateTime.UtcNow,
                    Note = ""
                }
            }
        };

        // Act
        var result = await _controller.SubmitCompensationValuesForSession(request);

        // Assert
        var badRequest = result.Result as BadRequestObjectResult;
        Assert.That(badRequest, Is.Not.Null);

        var problem = badRequest!.Value as ProblemDetails;
        Assert.That(problem, Is.Not.Null);
        Assert.That(problem!.Status, Is.EqualTo(400));
        Assert.That(problem.Title, Is.EqualTo("Session already has compensation values"));
    }


    [TearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    private void SeedData()
    {
        var therapist = new User
        {
            Id = "2",
            FirstName = "Test",
            LastName = "Therapist"
        };

        var patient = new User
        {
            Id = "1",
            FirstName = "Test",
            LastName = "Patient",
            Therapist = therapist
        };

        var approvedGame = new Game
        {
            Id = 1,
            Name = "TestGame",
            Publisher = "TestPublisher",
            Status = GameStatus.Approved,
            LowReferenceValue = "10",
            LowReferenceValueUnit = "ms",
            HighReferenceValue = "100",
            HighReferenceValueUnit = "ms"
        };

        var session = new Session
        {
            Id = 4,
            Patient = patient,
            Therapist = therapist,
            Game = approvedGame,
            SessionStart = DateTime.UtcNow
        };

        var affectedSide = new AffectedSideDefinition
        {
            Id = 3,
            Side = "left"
        };

        var patientSettings = new PatientSettings
        {
            Id = 1,
            UserId = "1",
            TherapistId = "2",
            AffectedSideId = 3,
            AffectedSide = affectedSide,
            CompensationThresholdYellow = 20,
            CompensationThresholdRed = 50
        };

        var exercise = new Exercise
        {
            Id = 4,
            Session = session,
            Status = ObservationStatus.Registered,
            StartDateTime = DateTime.UtcNow
        };

        var bodyparts = new List<BodypartDefinition>
        {
            new BodypartDefinition { Id = 1, Name = "Right shoulder" },
            new BodypartDefinition { Id = 2, Name = "Left shoulder" }
        };

        var compensationTypes = new List<CompensationTypeDefinition>
        {
            new CompensationTypeDefinition { Id = 1, Type = "Shoulder elevation" }
        };

        var metricDefinitions = new List<GameMetricDefinition>
        {
            new GameMetricDefinition { Id = 1, Name = "Accuracy", Game = approvedGame },
            new GameMetricDefinition { Id = 2, Name = "Speed", Game = approvedGame },
            new GameMetricDefinition { Id = 43, Name = "Compensation", Game = approvedGame },
        };

        approvedGame.MetricDefinitions = metricDefinitions;

        _context.AffectedSideDefinition.Add(affectedSide);
        _context.PatientSettings.Add(patientSettings);
        _context.User.AddRange(therapist, patient);
        _context.Game.Add(approvedGame);
        _context.Session.Add(session);
        _context.Exercise.Add(exercise);
        _context.GameMetricDefinition.AddRange(metricDefinitions);
        _context.BodypartDefinition.AddRange(bodyparts);
        _context.CompensationTypeDefinition.AddRange(compensationTypes);
        _context.SaveChanges();
    }

    public class StartGameResponse
    {
        public int Id { get; set; }
    }
}
