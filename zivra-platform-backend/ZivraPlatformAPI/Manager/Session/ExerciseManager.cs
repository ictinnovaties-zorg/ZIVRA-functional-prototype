using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZivraPlatformAPI.Models.DTO;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Repositories;

namespace ZivraPlatformAPI.Manager
{
    public class ExerciseManager
    {
        private readonly ApplicationDbContext _context;

        public ExerciseManager(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Exercise?> GetExerciseByIdAsync(int id)
        {
            return await _context.Exercise
                .Include(e => e.Session)
                    .ThenInclude(s => s.Patient)
                .Include(e => e.Session)
                    .ThenInclude(s => s.Therapist)
                .Include(e => e.Session)
                    .ThenInclude(s => s.Game)
                        .ThenInclude(g => g.MetricDefinitions)
                .Include(e => e.Metrics)
                    .ThenInclude(mv => mv.Metric)
                .FirstOrDefaultAsync(e => e.Id == id);
        }


        public async Task<List<Exercise>> GetExercisesBySessionId(int sessionId)
        {
            return await _context.Exercise
                .Include(e => e.Session)
                .Include(e => e.Session.Patient)
                .Include(e => e.Session.Therapist)
                .Include(e => e.Session.Game)
                .Include(e => e.Session.Game.MetricDefinitions)
                .Include(e => e.Metrics)
                .Where(e => e.Session.Id == sessionId).ToListAsync();
        }

        public async Task AddBvhIdentifierToExercise(int exerciseId, Guid bvhIdentifier)
        {
            try
            {
                Exercise? exercise = await _context.Exercise
                    .Include(e => e.Session)
                    .Include(e => e.Session.Patient)
                    .Include(e => e.Session.Therapist)
                    .Include(e => e.Session.Game)
                    .Include(e => e.Session.Game.MetricDefinitions)
                    .Include(e => e.Metrics)
                    .FirstOrDefaultAsync(e => e.Id == exerciseId);
                if (exercise == null)
                {
                    throw new Exception("Exercise not found");
                }
                exercise.BvhIdentifier = bvhIdentifier.ToString();
                _context.Exercise.Update(exercise);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task AddVideoUrlToExerciseAsync(int exerciseId, string videoUrl)
        {
            var exercise = await _context.Exercise.FindAsync(exerciseId);
            if (exercise == null)
            {
                throw new Exception("Exercise not found");
            }
            exercise.VideoIdentifier = videoUrl;
            await _context.SaveChangesAsync();
        }

        public async Task AddVideoUrlToSessionAsync(int sessionId, string videoUrl)
        {
            var exercise = await _context.Exercise
                .Where(e => e.Session.Id == sessionId)
                .OrderByDescending(e => e.StartDateTime)
                .FirstOrDefaultAsync();

            if (exercise == null)
            {
                throw new Exception("Exercise not found for session");
            }
            exercise.VideoIdentifier = videoUrl;
            await _context.SaveChangesAsync();
        }

        public async Task AddVideoUrlToLastPatientSessionAsync(string patientId, string videoUrl)
        {
            var session = await _context.Session
                .Where(s => s.Patient.Id == patientId)
                .OrderByDescending(s => s.SessionStart)
                .FirstOrDefaultAsync();

            if (session == null)
            {
                throw new Exception("No session found for this patient");
            }

            var exercise = await _context.Exercise
                .Where(e => e.Session.Id == session.Id)
                .OrderByDescending(e => e.StartDateTime)
                .FirstOrDefaultAsync();

            if (exercise == null)
            {
                throw new Exception("No exercise found for the patient's last session");
            }

            exercise.VideoIdentifier = videoUrl;
            await _context.SaveChangesAsync();
        }

        public async Task<ExerciseDto?> GetExerciseDtoByIdAsync(int id)
        {
            var exercise = await _context.Exercise
                .Include(e => e.Metrics)
                    .ThenInclude(mv => mv.Metric)
                .Include(e => e.Session)
                    .ThenInclude(s => s.Patient)
                .Include(e => e.Session)
                    .ThenInclude(s => s.Therapist)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exercise == null) return null;

            return new ExerciseDto
            {
                Id = exercise.Id,
                Note = exercise.Note,
                Status = exercise.Status,
                StartDateTime = exercise.StartDateTime,
                EndDateTime = exercise.EndDateTime,
                BvhIdentifier = exercise.BvhIdentifier,
                GeneralScore = exercise.GeneralScore,
                Metrics = exercise.Metrics.Select(mv => new GameMetricValueDto
                {
                    Id = mv.Id,
                    Value = mv.Value,
                    MetricName = mv.Metric.Name
                }).ToList(),
                // Voeg eventueel Session Patient en Therapist info toe als je dat wil in DTO
            };
        }

        public async Task<Exercise> EndExerciseAsync(EndGameDTO endGameDto)
        {
            var exercise = await _context.Exercise
                .Include(e => e.Session)
                    .ThenInclude(s => s.Game)
                .FirstOrDefaultAsync(e => e.Id == endGameDto.ExerciseId);

            if (exercise == null)
                throw new Exception($"Exercise with id {endGameDto.ExerciseId} not found.");

            // Update exercise
            exercise.GeneralScore = endGameDto.GeneralScore;
            exercise.EndDateTime = DateTime.UtcNow;
            exercise.Status = Hl7.Fhir.Model.ObservationStatus.Final;

            // Get metric definitions for this game
            var metricDefinitions = await _context.GameMetricDefinition
                .Where(m => m.Game.Id == exercise.Session.Game.Id)
                .ToListAsync();

            foreach (var metric in endGameDto.Metrics)
            {
                var metricDefinition = metricDefinitions
                    .FirstOrDefault(md => md.Name.ToLower() == metric.MetricName.ToLower());

                if (metricDefinition == null)
                    continue;

                var metricValue = new GameMetricValue
                {
                    Exercise = exercise,
                    Metric = metricDefinition,
                    Value = metric.MetricValue
                };

                await _context.GameMetricValue.AddAsync(metricValue);
            }

            await _context.SaveChangesAsync();

            return exercise;
        }
    }
}
