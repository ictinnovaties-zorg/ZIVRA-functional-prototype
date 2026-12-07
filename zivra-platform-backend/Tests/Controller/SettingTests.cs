using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;
using ZivraPlatformAPI.Manager.Setting;
using ZivraPlatformAPI.Models.DTO.Settings;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Presentation.V1.Controllers.Setting;
using ZivraPlatformAPI.Repositories;

namespace Tests.Unit.Controller;

[TestFixture]
public class SettingTests
{
    private ApplicationDbContext _context;
    private SettingController _settingController;
    private SettingManager _settingManager;
    private ILogger<SettingController> _logger;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("SettingControllerTestsDatabase")
            .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _context = new ApplicationDbContext(options);
        SeedData();

        _settingManager = new SettingManager(_context);
        _logger = new LoggerFactory().CreateLogger<SettingController>();
        _settingController = new SettingController(_settingManager);
    }

    #region GetPatientSettings Tests

    [Test]
    public async Task GetPatientSettings_ShouldReturnPatientSettingsDto_WhenValidPatientIdAndTherapistIdProvided()
    {
        // Arrange
        var patientId = "1";
        var therapistId = "2";

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, therapistId),
            new Claim(ClaimTypes.Role, "Therapist")
        }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        // Act
        var result = await _settingController.GetPatientSettings(patientId);

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);

        var dto = okResult!.Value as PatientSettingsDto;
        Assert.That(dto, Is.Not.Null);
        Assert.That(dto!.UserId, Is.EqualTo(patientId));
        Assert.That(dto.TherapistId, Is.EqualTo(therapistId));
        Assert.That(dto.CompensationThresholdYellow, Is.EqualTo(50));
        Assert.That(dto.CompensationThresholdRed, Is.EqualTo(75));
    }

    [Test]
    public async Task GetPatientSettings_ShouldReturnUnauthorized_WhenTherapistIdIsMissing()
    {
        // Arrange
        var patientId = "1";

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Role, "Therapist")
        }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        // Act
        var result = await _settingController.GetPatientSettings(patientId);

        // Assert
        var unauthorizedResult = result.Result as UnauthorizedResult;
        Assert.That(unauthorizedResult, Is.Not.Null);
    }

    [Test]
    public async Task GetPatientSettings_ShouldCreateAndReturnSettings_WhenSettingsDoNotExist()
    {
        // Arrange
        var patientId = "9999";
        var therapistId = "2";

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
        new Claim(ClaimTypes.NameIdentifier, therapistId),
        new Claim(ClaimTypes.Role, "Therapist")
    }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        // Act
        var result = await _settingController.GetPatientSettings(patientId);

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);

        var dto = okResult!.Value as PatientSettingsDto;
        Assert.That(dto, Is.Not.Null);
        Assert.That(dto!.UserId, Is.EqualTo(patientId));
        Assert.That(dto.TherapistId, Is.EqualTo(therapistId));
    }

    [Test]
    public async Task GetPatientSettings_ShouldIncludeAffectedSideDefinition_WhenAvailable()
    {
        // Arrange
        var patientId = "1";
        var therapistId = "2";

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, therapistId),
            new Claim(ClaimTypes.Role, "Therapist")
        }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        // Act
        var result = await _settingController.GetPatientSettings(patientId);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var dto = okResult!.Value as PatientSettingsDto;

        Assert.That(dto!.AffectedSideDefinition, Is.EqualTo("Right"));
    }

    #endregion

    #region GetAffectedSideDefinitions Tests

    [Test]
    public async Task GetAffectedSideDefinitions_ShouldReturnListOfAffectedSideDefinitions()
    {
        // Arrange
        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "2"),
            new Claim(ClaimTypes.Role, "Therapist")
        }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        // Act
        var result = await _settingController.GetAffectedSideDefinitions();

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);

        var dtos = okResult!.Value as List<AffectedSideDTO>;
        Assert.That(dtos, Is.Not.Null);
        Assert.That(dtos, Has.Count.EqualTo(2));
        Assert.That(dtos!.Any(a => a.Definition == "Right"), Is.True);
        Assert.That(dtos.Any(a => a.Definition == "Left"), Is.True);
    }

    #endregion

    #region CreateOrUpdatePatientSettings Tests

    [Test]
    public async Task CreateOrUpdatePatientSettings_ShouldCreateNewPatientSettings_WhenTheyDoNotExist()
    {
        // Arrange
        var patientId = "3"; // New patient without settings
        var therapistId = "2";

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, therapistId),
            new Claim(ClaimTypes.Role, "Therapist")
        }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var createDto = new CreatePatientSettingsDto
        {
            TherapistId = therapistId,
            AffectedSideId = 2,
            CompensationThresholdYellow = 60,
            YellowCompensationUsesGlobal = false,
            CompensationThresholdRed = 80,
            RedCompensationUsesGlobal = false,
            ShowLogs = true
        };

        // Act
        var result = await _settingController.CreateOrUpdatePatientSettings(patientId, createDto);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        Assert.That(createdResult, Is.Not.Null);
        Assert.That(createdResult!.ActionName, Is.EqualTo(nameof(SettingController.GetPatientSettings)));

        var dto = createdResult.Value as PatientSettingsDto;
        Assert.That(dto, Is.Not.Null);
        Assert.That(dto!.CompensationThresholdYellow, Is.EqualTo(60));
        Assert.That(dto.CompensationThresholdRed, Is.EqualTo(80));
        Assert.That(dto.ShowLogs, Is.True);
    }

    [Test]
    public async Task CreateOrUpdatePatientSettings_ShouldUpdateExistingPatientSettings_WhenTheyExist()
    {
        // Arrange
        var patientId = "1";
        var therapistId = "2";

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, therapistId),
            new Claim(ClaimTypes.Role, "Therapist")
        }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var updateDto = new CreatePatientSettingsDto
        {
            AffectedSideId = 1,
            CompensationThresholdYellow = 70,
            YellowCompensationUsesGlobal = true,
            CompensationThresholdRed = 90,
            RedCompensationUsesGlobal = true,
            ShowLogs = false
        };

        // Act
        var result = await _settingController.CreateOrUpdatePatientSettings(patientId, updateDto);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        Assert.That(createdResult, Is.Not.Null);

        var dto = createdResult!.Value as PatientSettingsDto;
        Assert.That(dto!.CompensationThresholdYellow, Is.EqualTo(70));
        Assert.That(dto.CompensationThresholdRed, Is.EqualTo(90));
        Assert.That(dto.YellowCompensationUsesGlobal, Is.True);
        Assert.That(dto.RedCompensationUsesGlobal, Is.True);
        Assert.That(dto.ShowLogs, Is.False);
    }

    [Test]
    public async Task CreateOrUpdatePatientSettings_ShouldReturnCreatedAtAction_WithCorrectRouteValues()
    {
        // Arrange
        var patientId = "3";
        var therapistId = "2";

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, therapistId),
            new Claim(ClaimTypes.Role, "Therapist")
        }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var createDto = new CreatePatientSettingsDto
        {
            TherapistId = therapistId,
            AffectedSideId = 2,
            CompensationThresholdYellow = 55,
            YellowCompensationUsesGlobal = false,
            CompensationThresholdRed = 85,
            RedCompensationUsesGlobal = false,
            ShowLogs = true
        };

        // Act
        var result = await _settingController.CreateOrUpdatePatientSettings(patientId, createDto);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        Assert.That(createdResult!.RouteValues["patientId"], Is.EqualTo(patientId));
    }

    #endregion

    #region GetGlobalSettings Tests

    [Test]
    public async Task GetGlobalSettings_ShouldReturnGlobalSettingsDTO_WhenValidTherapistIdProvided()
    {
        // Arrange
        var therapistId = "2";

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, therapistId),
            new Claim(ClaimTypes.Role, "Therapist")
        }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        // Act
        var result = await _settingController.GetGlobalSettings();

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);

        var dto = okResult!.Value as GlobalSettingsDTO;
        Assert.That(dto, Is.Not.Null);
        Assert.That(dto!.TherapistId, Is.EqualTo(therapistId));
        Assert.That(dto.GlobalCompensationThresholdYellow, Is.EqualTo(40));
        Assert.That(dto.GlobalCompensationThresholdRed, Is.EqualTo(70));
    }

    [Test]
    public async Task GetGlobalSettings_ShouldReturnUnauthorized_WhenTherapistIdIsMissing()
    {
        // Arrange
        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Role, "Therapist")
        }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        // Act
        var result = await _settingController.GetGlobalSettings();

        // Assert
        var unauthorizedResult = result.Result as UnauthorizedResult;
        Assert.That(unauthorizedResult, Is.Not.Null);
    }

    [Test]
    public async Task GetGlobalSettings_ShouldReturnNotFound_WhenGlobalSettingsDoNotExist()
    {
        // Arrange
        var therapistId = "99";

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, therapistId),
            new Claim(ClaimTypes.Role, "Therapist")
        }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        // Act
        var result = await _settingController.GetGlobalSettings();

        // Assert
        var notFoundResult = result.Result as NotFoundResult;
        Assert.That(notFoundResult, Is.Not.Null);
    }

    #endregion

    #region UpdateGlobalSettings Tests

    [Test]
    public async Task UpdateGlobalSettings_ShouldUpdateGlobalSettingsSuccessfully()
    {
        // Arrange
        var therapistId = "2";

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, therapistId),
            new Claim(ClaimTypes.Role, "Therapist")
        }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var updateDto = new UpdateGlobalSettingsDTO
        {
            GlobalCompensationThresholdYellow = 45,
            GlobalCompensationThresholdRed = 75
        };

        // Act
        var result = await _settingController.UpdateGlobalSettings(updateDto);

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);

        var dto = okResult!.Value as GlobalSettingsDTO;
        Assert.That(dto, Is.Not.Null);
        Assert.That(dto!.GlobalCompensationThresholdYellow, Is.EqualTo(45));
        Assert.That(dto.GlobalCompensationThresholdRed, Is.EqualTo(75));
    }

    [Test]
    public async Task UpdateGlobalSettings_ShouldReturnUnauthorized_WhenTherapistIdIsMissing()
    {
        // Arrange
        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Role, "Therapist")
        }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var updateDto = new UpdateGlobalSettingsDTO
        {
            GlobalCompensationThresholdYellow = 45,
            GlobalCompensationThresholdRed = 75
        };

        // Act
        var result = await _settingController.UpdateGlobalSettings(updateDto);

        // Assert
        var unauthorizedResult = result.Result as UnauthorizedResult;
        Assert.That(unauthorizedResult, Is.Not.Null);
    }

    [Test]
    public async Task UpdateGlobalSettings_ShouldReturnCorrectGlobalSettingsDTO_AfterUpdate()
    {
        // Arrange
        var therapistId = "2";

        var userClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, therapistId),
            new Claim(ClaimTypes.Role, "Therapist")
        }, "mock"));

        _settingController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = userClaims }
        };

        var updateDto = new UpdateGlobalSettingsDTO
        {
            GlobalCompensationThresholdYellow = 50,
            GlobalCompensationThresholdRed = 80
        };

        // Act
        var result = await _settingController.UpdateGlobalSettings(updateDto);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var dto = okResult!.Value as GlobalSettingsDTO;

        Assert.Multiple(() =>
        {
            Assert.That(dto!.TherapistId, Is.EqualTo(therapistId));
            Assert.That(dto.GlobalCompensationThresholdYellow, Is.EqualTo(50));
            Assert.That(dto.GlobalCompensationThresholdRed, Is.EqualTo(80));
        });
    }

    #endregion

    [TearDown]
    public void TearDown()
    {
        _settingController?.Dispose();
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

        var affectedSides = new List<AffectedSideDefinition>
        {
            new AffectedSideDefinition { Id = 1, Side = "Right" },
            new AffectedSideDefinition { Id = 2, Side = "Left" }
        };

        var patientSettings = new PatientSettings
        {
            Id = 1,
            UserId = "1",
            TherapistId = "2",
            AffectedSideId = 1,
            CompensationThresholdYellow = 50,
            YellowCompensationUsesGlobal = false,
            CompensationThresholdRed = 75,
            RedCompensationUsesGlobal = false,
            ShowLogs = true
        };

        var globalSettings = new GlobalSettings
        {
            TherapistId = "2",
            GlobalCompensationThresholdYellow = 40,
            GlobalCompensationThresholdRed = 70
        };

        _context.AffectedSideDefinition.AddRange(affectedSides);
        _context.User.AddRange(therapist, patient);
        _context.PatientSettings.Add(patientSettings);
        _context.GlobalSettings.Add(globalSettings);
        _context.SaveChanges();
    }
}
