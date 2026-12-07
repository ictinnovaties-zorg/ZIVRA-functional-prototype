using Microsoft.EntityFrameworkCore;
using ZivraPlatformAPI.Models.DTO.Game;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Repositories;

namespace ZivraPlatformAPI.Manager
{
    public class SessionManager
    {
        private readonly ApplicationDbContext _context;

        public SessionManager(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<List<Session>> GetAllSessionsFromTherapist(string therapistId)
        {
            return await _context.Session
                .Include(s => s.Patient)
                .Include(s => s.Therapist)
                .Include(s => s.Game)
                .Include(s => s.Game.MetricDefinitions)
                .Include(s => s.Exercises)
                .Where(s => s.Therapist.Id == therapistId).ToListAsync();
        }

        public async Task<List<Session>> GetAllSessionsFromPatient(string patientId)
        {
            return await _context.Session
                .Include(s => s.Patient)
                .Include(s => s.Therapist)
                .Include(s => s.Game)
                .Include(s => s.Game.MetricDefinitions)
                .Include(s => s.Exercises)
                .Where(s => s.Patient.Id == patientId).ToListAsync();
        }

        public async Task<Session?> GetSessionByIdAsync(int id)
        {
            return await _context.Session
                .Include(s => s.Patient)
                .Include(s => s.Therapist)
                .Include(s => s.Game)
                .Include(s => s.Game.MetricDefinitions)
                .Include(s => s.Exercises)
                    .ThenInclude(e => e.Metrics)
                        .ThenInclude(m => m.Metric)
                .FirstOrDefaultAsync(s => s.Id == id);
        }


        public async Task<Session?> GetLastSession()
        {
            return await _context.Session.OrderByDescending(s => s.Id).FirstOrDefaultAsync();
        }

        public async Task<Exercise> StartSessionAsync(User user,Game game, StartGameDTO startGame)
        {
            if (user.Therapist == null)
                throw new InvalidOperationException("User does not have a therapist assigned.");

            var session = new Session
            {
                Patient = user,
                Therapist = user.Therapist,
                Game = game,
                SessionStart = DateTime.UtcNow,
                BodySite = startGame.BodySite,
                Category = startGame.Category,
                Device = startGame.Device,
                Code = startGame.Code
            };

            var exercise = new Exercise
            {
                Session = session,
                StartDateTime = DateTime.UtcNow,
                Status = Hl7.Fhir.Model.ObservationStatus.Registered
            };

            _context.Session.Add(session);
            await _context.SaveChangesAsync();
            _context.Exercise.Add(exercise);
            await _context.SaveChangesAsync();

            return exercise;
        }
    }
}
