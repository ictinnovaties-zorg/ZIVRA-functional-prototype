using _24s1_qsd_server.Exceptions.Entity;
using Microsoft.EntityFrameworkCore;
using ZivraPlatformAPI.Models.DTO.Game;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Models.Enum;
using ZivraPlatformAPI.Repositories;

namespace ZivraPlatformAPI.Manager
{
    public class GameManager
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GameManager> _logger;

        public GameManager(ApplicationDbContext context, ILogger<GameManager> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Game>> GetAllGamesAsync(bool includePending = false)
        {
            var query = _context.Game.AsNoTracking();

            if (!includePending)
            {
                query = query.Where(g => g.Status == GameStatus.Approved);
            }

            return await query
                .Include(g => g.MetricDefinitions)
                .ToListAsync();
        }

        public async Task<Game?> GetGameByIdAsync(int id)
        {
            return await _context.Game
                .Include(g => g.MetricDefinitions)
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<Game> AddGameAsync(AddGameDTO gameDto)
        {
            var game = new Game
            {
                Name = gameDto.GameName,
                Publisher = gameDto.Publisher,
                LowReferenceValue = gameDto.LowReferenceValue,
                LowReferenceValueUnit = gameDto.LowReferenceValueUnit,
                HighReferenceValue = gameDto.HighReferenceValue,
                HighReferenceValueUnit = gameDto.HighReferenceValueUnit,
                Status = GameStatus.Pending
            };

            _context.Game.Add(game);
            await _context.SaveChangesAsync();

            if (gameDto.MetricDefinitions != null && gameDto.MetricDefinitions.Any())
            {
                var gameMetricDefinitions = gameDto.MetricDefinitions
                    .Select(metric => new GameMetricDefinition
                    {
                        Game = game,
                        Name = metric.Name,
                        Type = metric.Type
                    })
                    .ToList();

                _context.GameMetricDefinition.AddRange(gameMetricDefinitions);
            }

            if (gameDto.TrackedBones != null && gameDto.TrackedBones.Any())
            {
                var gameTrackedBones = gameDto.TrackedBones
                    .Select(bone => new GameTrackedBone
                    {
                        Game = game,
                        InGameBoneName = bone.InGameBoneName,
                        StandardizedBoneName = bone.StandardizedBoneName
                    })
                    .ToList();

                _context.GameTrackedBones.AddRange(gameTrackedBones);
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("New Game added with ID {GameId}", game.Id);
            return game;
        }

        public async Task<bool> UpdateGameStatusAsync(int gameId, GameStatus status)
        {
            var game = await _context.Game.FindAsync(gameId);
            if (game == null) return false;

            game.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<GameTrackedBone>> GetTrackedBonesAsync(int gameId)
        {
            var game = await _context.Game
                .Include(g => g.TrackedBones)
                .FirstOrDefaultAsync(g => g.Id == gameId);

            if (game == null)
            {
                throw new EntityNotFoundException();
            }

            return game.TrackedBones.ToList();
        }
    }
}
