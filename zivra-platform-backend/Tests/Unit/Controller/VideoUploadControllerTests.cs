using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using System.Security.Claims;
using System.Text;
using ZivraPlatformAPI.Interfaces.Services;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Presentation.V1.Controllers.Video;
using ZivraPlatformAPI.Repositories;

namespace Tests.Unit.Controller
{
    [TestFixture]
    public class VideoUploadControllerTests
    {
        private ApplicationDbContext _context;
        private VideoUploadController _controller;
        private Mock<IVideoUploadService> _videoUploadServiceMock;
        private ExerciseManager _exerciseManager;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            _context = new ApplicationDbContext(options);
            _context.Database.EnsureCreated();

            SeedData();

            _exerciseManager = new ExerciseManager(_context);
            _videoUploadServiceMock = new Mock<IVideoUploadService>();

            _controller = new VideoUploadController(_videoUploadServiceMock.Object, _exerciseManager);
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
        }

        private void SeedData()
        {
            var therapist = new User
            {
                Id = "therapist-1",
                UserName = "therapist@test.com",
                Email = "therapist@test.com",
                FirstName = "Test",
                LastName = "Therapist"
            };

            var game = new Game
            {
                Id = 1,
                Name = "Test Game",
                Publisher = "Test Publisher",
                LowReferenceValue = "0",
                LowReferenceValueUnit = "unit",
                HighReferenceValue = "100",
                HighReferenceValueUnit = "unit"
            };

            var patient = new User
            {
                Id = "patient-1",
                UserName = "patient@test.com",
                Email = "patient@test.com",
                FirstName = "Test",
                LastName = "Patient"
            };

            var session = new Session
            {
                Id = 10,
                Patient = patient,
                Therapist = therapist,
                Game = game,
                SessionStart = DateTime.UtcNow.AddMinutes(-10)
            };

            var exercise = new Exercise
            {
                Id = 20,
                Session = session,
                StartDateTime = DateTime.UtcNow.AddMinutes(-10),
                Status = Hl7.Fhir.Model.ObservationStatus.Registered
            };

            _context.User.Add(therapist);
            _context.Game.Add(game);
            _context.User.Add(patient);
            _context.Session.Add(session);
            _context.Exercise.Add(exercise);
            _context.SaveChanges();
        }

        private void SetUserContext(string userId, string role = "Patient")
        {
            var userClaims = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Role, role)
            ], "mock"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = userClaims }
            };
        }

        [Test]
        public async Task UploadVideo_ShouldReturnOk_WhenValidRequest()
        {
            // Arrange
            SetUserContext("patient-1");

            var request = _controller.ControllerContext.HttpContext.Request;
            request.ContentType = "video/webm; codecs=vp8";
            request.Body = new MemoryStream(Encoding.UTF8.GetBytes("fake video content"));

            string expectedUrl = "https://fake-blob-storage.com/video.mp4";
            _videoUploadServiceMock
                .Setup(x => x.UploadVideoAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(expectedUrl);

            // Act
            var result = await _controller.UploadVideo("2026-05-19T08:51:59.073Z");

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            // Verify the video URL was saved to the last exercise
            var exercise = await _context.Exercise.FirstOrDefaultAsync(e => e.Id == 20);
            Assert.That(exercise, Is.Not.Null);
            Assert.That(exercise.VideoIdentifier, Is.EqualTo(expectedUrl));
        }

        [Test]
        public async Task UploadVideo_ShouldReturnBadRequest_WhenContentTypeInvalid()
        {
            // Arrange
            SetUserContext("patient-1");

            var request = _controller.ControllerContext.HttpContext.Request;
            request.ContentType = "application/json"; // invalid type
            request.Body = new MemoryStream(Encoding.UTF8.GetBytes("fake content"));

            // Act
            var result = await _controller.UploadVideo("2026-05-19T08:51:59.073Z");

            // Assert
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.That(badRequestResult?.Value?.ToString(), Does.Contain("Invalid content type").IgnoreCase);
        }

        [Test]
        public async Task UploadVideo_ShouldReturnBadRequest_WhenTimestampMissing()
        {
            // Arrange
            SetUserContext("patient-1");

            var request = _controller.ControllerContext.HttpContext.Request;
            request.ContentType = "video/mp4";
            request.Body = new MemoryStream(Encoding.UTF8.GetBytes("fake content"));

            // Act
            var result = await _controller.UploadVideo(string.Empty);

            // Assert
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.That(badRequestResult?.Value?.ToString(), Does.Contain("timestamp is a required parameter").IgnoreCase);
        }

        [Test]
        public async Task UploadVideo_ShouldReturnUnauthorized_WhenUserIdMissing()
        {
            // Arrange
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            var request = _controller.ControllerContext.HttpContext.Request;
            request.ContentType = "video/mp4";
            request.Body = new MemoryStream(Encoding.UTF8.GetBytes("fake content"));

            // Act
            var result = await _controller.UploadVideo("2026-05-19T08:51:59.073Z");

            // Assert
            Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
            var unauthorizedResult = result as UnauthorizedObjectResult;
            Assert.That(unauthorizedResult?.Value?.ToString(), Does.Contain("User ID not found").IgnoreCase);
        }
    }
}
