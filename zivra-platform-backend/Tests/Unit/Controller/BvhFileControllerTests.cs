using Hl7.Fhir.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZivraPlatformAPI.Presentation.V1.Controllers;
using ZivraPlatformAPI.Interfaces.Repositories;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.DTO;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Repositories;

namespace Tests.Unit.Controller
{
    [TestFixture]
    public class BvhFileControllerTests
    {
        private Mock<IBvhFileStorageService> _bvhFileServiceMock;
        private ApplicationDbContext _context;
        private Mock<ILogger<BvhFileController>> _loggerMock;
        private ExerciseManager _exerciseManager;
        private BvhFileController _controller;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            _context = new ApplicationDbContext(options);

            // Mock dependencies
            _bvhFileServiceMock = new Mock<IBvhFileStorageService>();
            _loggerMock = new Mock<ILogger<BvhFileController>>();
            _exerciseManager = new ExerciseManager(_context);

            // Seed data
            SeedData();

            // Initialize controller
            _controller = new BvhFileController(
                _bvhFileServiceMock.Object,
                _context,
                _loggerMock.Object,
                null,
                _exerciseManager
            );
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
            _controller.Dispose();
        }

        [Test]
        public void CreateBvhFileForExercise_ShouldReturnBvhId_WhenCalledSuccessfully()
        {
            var projectDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var filePath = Path.Combine(projectDirectory, @"MockData/BvhHeader.txt");

            var bvhFileHeader = File.ReadAllText(filePath);
            var createBvhFileDTO = new ZivraPlatformAPI.Presentation.V1.Requests.CreateBvhFileRequestV1
            {
                BvhFileHeader = bvhFileHeader,
                FrameTime = "0.033",
                ExerciseId = 1
            };

            var expectedBvhId = Guid.NewGuid();
            _bvhFileServiceMock
                .Setup(service => service.Create(It.IsAny<BvhFile>()))
                .Returns(expectedBvhId);

            var result = _controller.CreateBvhFileForExercise(createBvhFileDTO);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());


            // Verify that the BvhFile was created and linked to the exercise
            var exercise = _context.Exercise.FirstOrDefault(e => e.Id == createBvhFileDTO.ExerciseId);
            Assert.That(exercise, Is.Not.Null);
            Assert.That(exercise.BvhIdentifier, Is.EqualTo(expectedBvhId.ToString()));
        }

        private void SeedData()
        {

            var therapist = new User
            {
                Id = "2",
                FirstName = "Test",
                LastName = "User",
            };

            var patient = new User
            {
                Id = "1",
                FirstName = "Test",
                LastName = "User",
                Therapist = therapist
            };


            var game = new Game
            {
                Id = 1,
                Name = "TestGame",
                Publisher = "TestPublisher",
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
                Game = game,
                SessionStart = DateTime.UtcNow
            };

            var exercise = new Exercise
            {
                Id = 1,
                Session = session,
                Status = ObservationStatus.Registered,
                StartDateTime = DateTime.UtcNow
            };

            var metricDefinitions = new List<GameMetricDefinition>
    {
        new GameMetricDefinition { Id = 1, Name = "Accuracy", Game = game },
        new GameMetricDefinition { Id = 2, Name = "Speed", Game = game }
    };
            _context.User.Add(therapist);
            _context.User.Add(patient);
            _context.Game.Add(game);
            _context.Session.Add(session);
            _context.Exercise.Add(exercise);
            _context.GameMetricDefinition.AddRange(metricDefinitions);
            _context.SaveChanges();
        }
    }
}
