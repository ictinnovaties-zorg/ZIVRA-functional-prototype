// Managers/Patient/PatientManager.cs
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NuGet.Configuration;
using ZivraPlatformAPI.Manager.Setting;
using ZivraPlatformAPI.Models.DTO.User;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Repositories;

namespace ZivraPlatformAPI.Manager.Patient
{
    public class PatientManager
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Models.Entity.User> _userManager;
        private readonly SettingManager _settingManager;

        public PatientManager(ApplicationDbContext context, UserManager<Models.Entity.User> userManager, SettingManager settingManager)
        {
            _context = context;
            _userManager = userManager;
            _settingManager = settingManager;
        }

        public async Task<(bool Success, string? ErrorMessage)> AssignPatientToTherapist(string email, string therapistId)
        {
            var patient = await (from u in _context.Users
                                 join ur in _context.UserRoles on u.Id equals ur.UserId
                                 join r in _context.Roles on ur.RoleId equals r.Id
                                 where u.Email == email && r.Name == "Patient"
                                 select u).FirstOrDefaultAsync();

            if (patient == null)
                return (false, "Patient not found");

            if (!string.IsNullOrEmpty(patient.TherapistId))
                return (false, "Patient already assigned to a therapist");

            patient.TherapistId = therapistId;
            await _context.SaveChangesAsync();

            await _settingManager.CreatePatientSettingsAsync(patient.Id, therapistId);

            return (true, null);
        }

        public async Task<bool> RemovePatientFromTherapist(string patientId, string therapistId)
        {
            // Find the patient who belongs to the given therapist
            var patient = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == patientId && u.TherapistId == therapistId);

            if (patient == null) return false;

            patient.TherapistId = null;

            var settings = await _context.PatientSettings
                           .FirstOrDefaultAsync(ps => ps.UserId == patientId && ps.TherapistId == therapistId);

            if (settings != null)
            {
                _context.PatientSettings.Remove(settings);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<PatientDTO>> GetAllByRole(string role)
        {
            return await (from u in _context.Users
                          join ur in _context.UserRoles on u.Id equals ur.UserId
                          join r in _context.Roles on ur.RoleId equals r.Id
                          where r.Name == role
                          select new PatientDTO
                          {
                              Id = u.Id,
                              FirstName = u.FirstName,
                              LastName = u.LastName,
                              Email = u.Email,
                          }).ToListAsync();
        }

        public async Task<(bool, string)> SetTreatmentPaused(string patientId, bool paused)
        {
            var patient = await _userManager.FindByIdAsync(patientId);

            if (patient == null)
                return (false, "Patient not found");


            if(patient.TherapistId == null)
                return (false, "Patient is not assigned to a therapist");

            patient.IsTreatmentPaused = paused;

            var result = await _userManager.UpdateAsync(patient);

            return (result.Succeeded, result.Succeeded ? "Treatment status updated successfully" : "Failed to update treatment status");
        }

        public async Task<List<PatientDTO>> GetPatientsByTherapistId(string therapistId, PatientFilterDTO filters)
        {
            var query = _context.Users
                .Where(u => u.TherapistId == therapistId)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(filters.Search))
            {
                query = query.Where(u =>
                    u.FirstName.Contains(filters.Search) ||
                    u.LastName.Contains(filters.Search) ||
                    u.Email.Contains(filters.Search));
            }

            // Apply sorting
            switch (filters.SortBy?.ToLower())
            {
                case "name":
                    query = filters.SortOrder == "desc"
                        ? query.OrderByDescending(u => u.LastName)
                        : query.OrderBy(u => u.LastName);
                    break;
            }

            return await query
                .Select(u => new PatientDTO
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    IsTreatmentPaused = u.IsTreatmentPaused
                })
                .ToListAsync();
        }
    }
}
