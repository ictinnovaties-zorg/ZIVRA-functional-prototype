using Microsoft.EntityFrameworkCore;
using ZivraPlatformAPI.Models.DTO.Compensation;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Repositories;

namespace ZivraPlatformAPI.Manager
{
    public class GameMetricManager
    {
        private readonly ApplicationDbContext _context;
        private readonly ExerciseManager _exerciseManager;

        public GameMetricManager(ApplicationDbContext context, ExerciseManager exerciseManager)
        {
            _context = context;
            _exerciseManager = exerciseManager;
        }


        public async Task AddMultipleGameMetricDefinitions(IEnumerable<GameMetricDefinition> gameMetricDefinitions)
        {
            //TODO Make sure that the game metric definitions are unique
            _context.GameMetricDefinition.AddRange(gameMetricDefinitions);
            await _context.SaveChangesAsync();
        }

        public async Task<List<GameMetricDefinition>> GetMetricDefinitionsGame(int gameId)
        {
            return await _context.GameMetricDefinition.Where(gmd => gmd.Game.Id == gameId).ToListAsync();
        }

        public async Task<List<CompensationValue>> GetCompensationValuesBySessionIdAsync(int sessionId)
        {
            return await _context.CompensationValue
                .Include(cv => cv.GameMetricValue)
                .ThenInclude(gmv => gmv.Exercise)
                .ThenInclude(e => e.Session)
                .Include(cv => cv.Bodypart)
                .Include(cv => cv.CompensationType)
                .Where(cv => cv.GameMetricValue.Exercise.Session.Id == sessionId)
                .ToListAsync();
        }

        public async Task AddCompensationValueAsync(int sessionId, AddCompensationValueDTO newCompensationValue)
        {
            var exercises = await _exerciseManager.GetExercisesBySessionId(sessionId);
            var exercise = exercises.FirstOrDefault();

            if (exercise == null)
                throw new Exception($"No exercises found for session {sessionId}");

            var metricDefinition = exercise.Session.Game.MetricDefinitions
                .FirstOrDefault(def => def.Name == "Compensation");

            var existingMetric = exercise.Metrics
                .FirstOrDefault(m => m.Metric.Name == "Compensation");

            GameMetricValue targetMetricValue = existingMetric;

            if (targetMetricValue == null)
            {
                targetMetricValue = new GameMetricValue
                {
                    Exercise = exercise,
                    Metric = metricDefinition
                };
                await _context.GameMetricValue.AddAsync(targetMetricValue);
            }

            var bodypart = await _context.BodypartDefinition
                .FirstOrDefaultAsync(def => def.Name.ToLower() == newCompensationValue.Bodypart.ToLower());

            if (bodypart == null)
                throw new ArgumentException($"Unknown bodypart '{newCompensationValue.Bodypart}'");

            var compensationType = await _context.CompensationTypeDefinition
                .FirstOrDefaultAsync(def => def.Type.ToLower() == newCompensationValue.CompensationType.ToLower());

            if (compensationType == null)
                throw new ArgumentException($"Unknown compensation type '{newCompensationValue.CompensationType}'");

            var compensationValue = new CompensationValue
            {
                GameMetricValue = targetMetricValue,
                StartDateTime = newCompensationValue.StartDateTime.ToUniversalTime(),
                EndDateTime = newCompensationValue.EndDateTime.ToUniversalTime(),
                BodypartId = bodypart.Id,
                CompensationTypeId = compensationType.Id,
                Note = newCompensationValue.Note
            };

            await _context.CompensationValue.AddAsync(compensationValue);
            await _context.SaveChangesAsync();
        }

        public async Task<int> AddCompensationValuesAsync(int sessionId, IEnumerable<AddCompensationValueDTO> values)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var exercises = await _exerciseManager.GetExercisesBySessionId(sessionId);
            var exercise = exercises.FirstOrDefault()
                ?? throw new Exception("No exercise found");

            var metric = exercise.Metrics
                .FirstOrDefault(m => m.Metric.Name == "Compensation");

            if (metric is null)
            {
                var def = exercise.Session.Game.MetricDefinitions
                    .First(d => d.Name == "Compensation");

                metric = new GameMetricValue
                {
                    Exercise = exercise,
                    Metric = def
                };

                _context.GameMetricValue.Add(metric);
            }

            var bodyparts = await _context.BodypartDefinition.ToDictionaryAsync(
                p => p.Name.ToLower());

            var types = await _context.CompensationTypeDefinition.ToDictionaryAsync(
                t => t.Type.ToLower());

            foreach (var dto in values)
            {
                var entity = new CompensationValue
                {
                    GameMetricValue = metric,
                    BodypartId = bodyparts[dto.Bodypart.ToLower()].Id,
                    CompensationTypeId = types[dto.CompensationType.ToLower()].Id,
                    StartDateTime = dto.StartDateTime.ToUniversalTime(),
                    EndDateTime = dto.EndDateTime.ToUniversalTime(),
                    Note = dto.Note
                };

                _context.CompensationValue.Add(entity);
            }

            var inserted = await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return inserted;
        }

        public async Task<CompensationDefinitionsDTO> GetCompensationOptionsAsync()
        {
            var bodyparts = await _context.BodypartDefinition
                .OrderBy(x => x.Id)
                .Select(x => x.Name)
                .ToListAsync();

            var compensationTypes = await _context.CompensationTypeDefinition
                .OrderBy(x => x.Id)
                .Select(x => x.Type)
                .ToListAsync();

            var result = new CompensationDefinitionsDTO
            {
                Bodyparts = bodyparts,
                CompensationTypes = compensationTypes,
            };

            return result;
        }

        public async Task<bool> DeleteCompensationValue(int id)
        {
            var entity = await _context.CompensationValue.FindAsync(id);
            if (entity == null) return false;

            _context.CompensationValue.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task UpdateCompensationValueAsync(int compensationValueId, UpdateCompensationValueDTO updated)
        {
            var existing = await _context.CompensationValue
                .FirstOrDefaultAsync(c => c.Id == compensationValueId);

            if (existing == null)
                throw new KeyNotFoundException($"Compensation value with ID {compensationValueId} not found.");

            if (!string.IsNullOrWhiteSpace(updated.Bodypart))
            {
                var bodypart = await _context.BodypartDefinition
                    .FirstOrDefaultAsync(def => def.Name.ToLower() == updated.Bodypart.ToLower());

                if (bodypart == null)
                    throw new ArgumentException($"Unknown bodypart '{updated.Bodypart}'");

                existing.BodypartId = bodypart.Id;
            }

            if (!string.IsNullOrWhiteSpace(updated.CompensationType))
            {
                var compType = await _context.CompensationTypeDefinition
                    .FirstOrDefaultAsync(def => def.Type.ToLower() == updated.CompensationType.ToLower());

                if (compType == null)
                    throw new ArgumentException($"Unknown compensation type '{updated.CompensationType}'");

                existing.CompensationTypeId = compType.Id;
            }

            if (updated.StartDateTime.HasValue)
                existing.StartDateTime = updated.StartDateTime.Value.ToUniversalTime();

            if (updated.EndDateTime.HasValue)
                existing.EndDateTime = updated.EndDateTime.Value.ToUniversalTime();

            if (updated.Note != null)
                existing.Note = updated.Note;

            await _context.SaveChangesAsync();
        }

    }
}

