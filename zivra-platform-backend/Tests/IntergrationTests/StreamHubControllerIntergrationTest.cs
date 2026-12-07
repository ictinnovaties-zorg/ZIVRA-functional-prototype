using Microsoft.AspNetCore.SignalR;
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
using ZivraPlatformAPI.Interfaces.Stream;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Models.Motion;
using ZivraPlatformAPI.Repositories;

namespace Tests.IntergrationTests
{
    [TestFixture]
    public class StreamHubControllerIntergrationTest
    {
        private Mock<ILiveService> _mockLiveService;
        private Mock<IBvhFileStorageService> _mockBvhFileStorageService;
        private Mock<IStreamManagerService> _mockStreamManagerService;
        private GameManager _gameManager;

        private Mock<HubCallerContext> _mockHubCallerContext;
        private Mock<IHubCallerClients> _mockClients;
        private StreamHubController _hub;
        private ApplicationDbContext _context;

        [SetUp]
        public void SetUp()
        {
            _mockLiveService = new Mock<ILiveService>();
            _mockBvhFileStorageService = new Mock<IBvhFileStorageService>();
            _mockStreamManagerService = new Mock<IStreamManagerService>();
            _mockHubCallerContext = new Mock<HubCallerContext>();
            // Create DbContextOptions for ApplicationDbContext
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("TestDatabase")
            .Options;

            // Create a mock ApplicationDbContext with the required options
            _context = new ApplicationDbContext(options);
            SeedDatabase();
            // Mock the GameManager with the mock ApplicationDbContext and ILogger
            var logger = new Mock<ILogger<GameManager>>().Object;
            _gameManager = new GameManager(_context, logger);


            _mockClients = new Mock<IHubCallerClients>();

            _hub = new StreamHubController(

                _mockStreamManagerService.Object,
                _mockLiveService.Object,
                _mockBvhFileStorageService.Object,
                _gameManager)
            {
                Context = _mockHubCallerContext.Object,
                Clients = _mockClients.Object
            };
        }


        [Test]
        public async Task SubscribeToLive_ShouldSubscribeClientAndAnalyzeBvh()
        {
            // Arrange
            var connectionId = "test-connection-id";
            _mockHubCallerContext.Setup(c => c.ConnectionId).Returns(connectionId);

            var guid = Guid.NewGuid();

            // Read the BvhHeader from the MockData file
            var projectDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var filePath = Path.Combine(projectDirectory, @"MockData/BvhHeader.txt");
            var bvhFileHeaderContent = File.ReadAllText(filePath);
            var bvhHeader = new BvhFileHeader(bvhFileHeaderContent);

            // Mock a valid BvhFile
            var mockBvhFile = new Mock<BvhFile>(bvhHeader);
            mockBvhFile.Setup(b => b.GetFrames()).Returns(new List<List<float>>
            {
                new List<float> { 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f,1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f,1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f,1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f,1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f,1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f },
                new List<float> { 4.0f, 5.0f, 6.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f }
            });
            mockBvhFile.Setup(b => b.GetHeader()).Returns(bvhHeader);

            _mockBvhFileStorageService.Setup(s => s.GetSingle(guid)).Returns(mockBvhFile.Object);

            var configs = new List<MotionAnalysisConfig>
            {
                new MotionAnalysisConfig
                {
                    MotionType = "RangeOfMotion",
                    Bones = new List<BoneMotionAnalysis>
                    {
                        new BoneMotionAnalysis("RightUpLeg", 'x')
                    }
                }
            };

            await _hub.SubscribeToLive(guid,1, configs);

            _mockLiveService.Verify(s => s.Subscribe(connectionId, guid), Times.Once);
            _mockBvhFileStorageService.Verify(s => s.GetSingle(guid), Times.Once);
        }

        public void SeedDatabase()
        {
            // Seed the GameManager with test data
            var game = new Game
            {
                Id = 1,
                Name = "Test Game",
                Publisher = "Test Publisher",
                LowReferenceValue = "1",
                HighReferenceValue = "2",
                LowReferenceValueUnit = "unit",
                HighReferenceValueUnit = "unit",
                TrackedBones = new List<GameTrackedBone>
                {
                    new GameTrackedBone
                    {
                        InGameBoneName = "RightUpLeg",
                        StandardizedBoneName = "RightUpLeg",
                    },
                }

            };
            _context.Add(game);
            _context.SaveChanges();
        }

        [TearDown]
        public void TearDown()
        {
            _hub?.Dispose();
            if (_context != null)
            {
                _context.Database.EnsureDeleted();
                _context.Dispose();
            }
        }
    }
}
