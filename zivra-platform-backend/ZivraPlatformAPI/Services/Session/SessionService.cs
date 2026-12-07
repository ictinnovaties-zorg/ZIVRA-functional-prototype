using Microsoft.AspNetCore.Identity;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Repositories;
namespace ZivraPlatformAPI.Services.Session
{
    public class SessionService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public SessionService(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<Models.Entity.Session> CreateSessionAsync(User patient, User therapist, Game game, string? category, string? code, string? device, string? bodySite)
        {
            var session = new Models.Entity.Session
            {
                Patient = patient,
                Therapist = therapist,
                Game = game,
                SessionStart = DateTime.UtcNow,
                Category = category,
                Code = code,
                Device = device,
                BodySite = bodySite
            };

            _context.Session.Add(session);
            await _context.SaveChangesAsync();

            return session;
        }

        public async Task<Exercise> CreateExerciseAsync(Models.Entity.Session session)
        {
            var exercise = new Exercise
            {
                Session = session,
                StartDateTime = DateTime.UtcNow,
                Status = Hl7.Fhir.Model.ObservationStatus.Registered
            };

            _context.Exercise.Add(exercise);
            await _context.SaveChangesAsync();

            return exercise;
        }
    }
}

