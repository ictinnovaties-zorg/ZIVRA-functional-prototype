using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZivraPlatformAPI.Interfaces.Repositories;
using ZivraPlatformAPI.Interfaces.Stream;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Models.BVH;
using ZivraPlatformAPI.Models.DTO;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Models.Motion;
using ZivraPlatformAPI.Repositories;
using ZivraPlatformAPI.Services.Motion;

namespace Tests.Unit.Services
{
    [TestFixture]
    public class MotionAnalyzeServiceTest
    {
        private Mock<IBvhFileStorageService> _mockBvhFileStorageService;
        private Mock<ILiveService> _mockLiveService;
        private GameManager _gameManager;
        private List<MotionAnalysisConfig> _configs;
        private BvhMotionAnalyseService _service;
        private BvhFileHeader _bvhHeader;
        private ApplicationDbContext _context;

        [SetUp]
        public void SetUp()
        {
            _mockBvhFileStorageService = new Mock<IBvhFileStorageService>();
            _mockLiveService = new Mock<ILiveService>();

            // Create DbContextOptions for ApplicationDbContext
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("MotionAnalyzeServiceTestDatabase")
            .Options;

            // Create a mock ApplicationDbContext with the required options
            _context = new ApplicationDbContext(options);
            SeedDatabase();
            // Mock the GameManager with the mock ApplicationDbContext and ILogger
            var logger = new Mock<ILogger<GameManager>>().Object;
            _gameManager = new GameManager(_context, logger);
            

            // Read the BvhHeader from the MockData file
            var projectDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var filePath = Path.Combine(projectDirectory, @"MockData/BvhHeader.txt");
            var bvhFileHeaderContent = File.ReadAllText(filePath);
            _bvhHeader = new BvhFileHeader(bvhFileHeaderContent);

            _configs = new List<MotionAnalysisConfig>
            {
                new MotionAnalysisConfig
                {
                    MotionType = "RangeOfMotion",
                    Bones = new List<BoneMotionAnalysis>
                    {
                        new BoneMotionAnalysis("ZivraStandardName_Hip", 'x')
                    }
                }
            };

            _service = new BvhMotionAnalyseService(
                _mockBvhFileStorageService.Object,
                _mockLiveService.Object,
                _gameManager,
                _configs,
                1
            );
        }

        [Test]
        public void AnalyzeBvh_ShouldProcessFramesAndInformLiveRecipients()
        {
            // Arrange
            var bvhId = Guid.NewGuid();
            var mockBvhFile = new Mock<BvhFile>(_bvhHeader);
            mockBvhFile.Setup(b => b.GetFrames()).Returns(new List<List<float>>
            {
                new List<float> { 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f },
                new List<float> { 4.0f, 5.0f, 6.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f }
            });
            mockBvhFile.Setup(b => b.GetHeader()).Returns(_bvhHeader);

            _mockBvhFileStorageService.Setup(s => s.GetSingle(bvhId)).Returns(mockBvhFile.Object);

            // Act
            _service.AnalyzeBvh(bvhId);

            // Assert
            _mockLiveService.Verify(s => s.InformLiveRecipients(
                bvhId,
                It.IsAny<float[]>(),
                It.IsAny<List<MotionResult>>()
            ), Times.Exactly(2)); 
        }

        [Test]
        public void AnalyzeBvhFrame_ShouldReturnCorrectFramesUpdateDTO()
        {
            _service = new BvhMotionAnalyseService(
                _mockBvhFileStorageService.Object,
                _mockLiveService.Object,
                _gameManager,
                _configs,
                1
            );
            var frame = new List<float> { 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f };
      
            var result = _service.AnalyzeBvhFrame(frame, _bvhHeader);

            Assert.IsNotNull(result);
            Assert.That(result.Frames, Is.EqualTo(frame.ToArray()));
            Assert.That(result.Result.Count, Is.EqualTo(1));
            Assert.That(result.Result[0].MotionType, Is.EqualTo("RangeOfMotion"));
            Assert.That(result.Result[0].BoneNames[0], Is.EqualTo("ZivraStandardName_Hip x"));
        }

        [Test]
        [TestCase("Hip", "Hip",'x')]
        [TestCase("LeftUpLeg", "Left_UpLeg", 'x')]

        public void DifferentBvhBoneNames_StillCorrect(string bonebvh,string bonestandard,char axis)
        {
            _configs = new List<MotionAnalysisConfig>
            {
                new MotionAnalysisConfig
                {
                    MotionType = "RangeOfMotion",
                    Bones = new List<BoneMotionAnalysis>
                    {
                        new BoneMotionAnalysis(bonestandard, axis)
                    }
                }
            };

            _service = new BvhMotionAnalyseService(
               _mockBvhFileStorageService.Object,
               _mockLiveService.Object,
               _gameManager,
               _configs,
               1
           );
            var frame = new List<float> { 1.0f, 2.0f, 3.0f, 1.0f, 2.0f, 3.0f };

            var result = _service.AnalyzeBvhFrame(frame, _bvhHeader);

            Assert.IsNotNull(result);
            Assert.That(result.Frames, Is.EqualTo(frame.ToArray()));
            Assert.That(result.Result.Count, Is.EqualTo(1));
            Assert.That(result.Result[0].MotionType, Is.EqualTo("RangeOfMotion"));
            Assert.That(result.Result[0].BoneNames[0], Is.EqualTo(bonestandard+" "+axis));
        }

        public void SeedDatabase()
        {
            _context.Game.RemoveRange(_context.Game);
            _context.SaveChanges();
            // Seed the GameManager with test data
            var game = new Game
            {
                Id = 1,
                Name = "Test Game",
                Publisher = "Test Publisher",
                LowReferenceValue ="1",
                HighReferenceValue = "2",
                LowReferenceValueUnit = "unit",
                HighReferenceValueUnit = "unit",

            };
            game.TrackedBones = new List<GameTrackedBone>
                {
                    new GameTrackedBone
                    {
                        Game = game,
                        StandardizedBoneName = "ZivraStandardName_Hip",
                        InGameBoneName = "Hip"
                    },
                    new GameTrackedBone
                    {
                        Game = game,
                        StandardizedBoneName = "Left_UpLeg",
                        InGameBoneName = "LeftUpLeg"
                    },
                    new GameTrackedBone
                    {
                        Game = game,
                        StandardizedBoneName = "Hip",
                        InGameBoneName = "Hip"
                    }
                };
            _context.Add(game);
            _context.SaveChanges();

        }
        [TearDown]
        public void TearDown()
        {
            if (_context != null)
            {
                _context.Database.EnsureDeleted();
                _context.Dispose();
            }
        }
    }
}
