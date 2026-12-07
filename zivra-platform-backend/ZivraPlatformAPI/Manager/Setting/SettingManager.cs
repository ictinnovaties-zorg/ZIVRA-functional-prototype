using Microsoft.EntityFrameworkCore;
using NuGet.Configuration;
using System.Security.Claims;
using ZivraPlatformAPI.Models.DTO.Settings;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Repositories;

namespace ZivraPlatformAPI.Manager.Setting
{
    public class SettingManager
    {
        private readonly ApplicationDbContext _context;
        public SettingManager(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PatientSettings> GetPatientSettingsAsync(string patientId, string therapistId)
        {
            var settings = await _context.PatientSettings
                .Include(ps => ps.AffectedSide)
                .FirstOrDefaultAsync(ps => ps.UserId == patientId);

            if (settings == null)
            {
                settings = await CreatePatientSettingsAsync(patientId, therapistId);
            }
            return settings;
        }

        public async Task<List<AffectedSideDTO>> GetAffectedSideDefinitionsAsync()
        {
            return await _context.AffectedSideDefinition
                            .Select(a => new AffectedSideDTO
                            {
                                Id = a.Id,
                                Definition = a.Side
                            })
                            .ToListAsync();
        }

        public async Task<PatientSettings> CreateOrUpdatePatientSettingsAsync(string patientId, CreatePatientSettingsDto dto)
        {
            var settings = await _context.PatientSettings
                .FirstOrDefaultAsync(ps => ps.UserId == patientId);

            if (settings == null)
            {
                settings = new PatientSettings
                {
                    UserId = patientId,
                    TherapistId = dto.TherapistId,
                    CompensationThresholdYellow = dto.CompensationThresholdYellow,
                    YellowCompensationUsesGlobal = dto.YellowCompensationUsesGlobal,
                    CompensationThresholdRed = dto.CompensationThresholdRed,
                    RedCompensationUsesGlobal = dto.RedCompensationUsesGlobal,
                    AffectedSideId = dto.AffectedSideId,
                    ShowLogs = dto.ShowLogs
                };

                _context.PatientSettings.Add(settings);
            }
            else
            {
                settings.TherapistId = dto.TherapistId;
                settings.CompensationThresholdYellow = dto.CompensationThresholdYellow;
                settings.YellowCompensationUsesGlobal = dto.YellowCompensationUsesGlobal;
                settings.CompensationThresholdRed = dto.CompensationThresholdRed;
                settings.RedCompensationUsesGlobal = dto.RedCompensationUsesGlobal;
                settings.AffectedSideId = dto.AffectedSideId;
                settings.ShowLogs = dto.ShowLogs;
            }

            await _context.SaveChangesAsync();
            return settings;
        }

        public async Task<GlobalSettings> GetGlobalSettingsByTherapistIdAsync(string therapistId)
        {
            var settings = await _context.GlobalSettings
                .FirstOrDefaultAsync(gs => gs.TherapistId == therapistId);

            if (settings == null)
            {
                await CreateGlobalSettingsForTherapistAsync(therapistId);
            }
            return settings;
        }

        public async Task<GlobalSettings> UpdateGlobalSettingsAsync(string therapistId, UpdateGlobalSettingsDTO dto)
        {
            var settings = await _context.GlobalSettings
                .FirstOrDefaultAsync(gs => gs.TherapistId == therapistId);

            if (settings == null)
                throw new KeyNotFoundException($"Global settings not found for therapist {therapistId}");

            settings.GlobalCompensationThresholdYellow = dto.GlobalCompensationThresholdYellow;
            settings.GlobalCompensationThresholdRed = dto.GlobalCompensationThresholdRed;

            await _context.SaveChangesAsync();
            return settings;
        }

        public async Task<GlobalSettings> CreateGlobalSettingsForTherapistAsync(string therapistId)
        {
            var globalSettings = await _context.GlobalSettings
                .FirstOrDefaultAsync(gs => gs.TherapistId == therapistId);

            if (globalSettings == null)
            {
                globalSettings = new GlobalSettings
                {
                    TherapistId = therapistId,
                    GlobalCompensationThresholdYellow = 20,
                    GlobalCompensationThresholdRed = 40
                };

                _context.GlobalSettings.Add(globalSettings);
                await _context.SaveChangesAsync();
            }

            return globalSettings;
        }

        public async Task<PatientSettings> CreatePatientSettingsAsync(string patientId, string therapistId)
        {
            var globalSettings = await _context.GlobalSettings
                .FirstOrDefaultAsync(gs => gs.TherapistId == therapistId);

            if(globalSettings == null)
            {
                globalSettings = await CreateGlobalSettingsForTherapistAsync(therapistId);
            }

            var settings = new PatientSettings
            {
                UserId = patientId,
                TherapistId = therapistId,
                AffectedSideId = 3,
                CompensationThresholdYellow = globalSettings.GlobalCompensationThresholdYellow,
                YellowCompensationUsesGlobal = true,
                CompensationThresholdRed = globalSettings.GlobalCompensationThresholdRed,
                RedCompensationUsesGlobal = true,
                ShowLogs = false
            };

            _context.PatientSettings.Add(settings);
            await _context.SaveChangesAsync();
            return settings;

        }
    }
}
