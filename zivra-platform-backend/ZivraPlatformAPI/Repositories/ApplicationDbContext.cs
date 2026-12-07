using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.General;
using ZivraPlatformAPI.Interfaces.Repositories;
using ZivraPlatformAPI.Models.Entity;

namespace ZivraPlatformAPI.Repositories
{
    public class ApplicationDbContext : IdentityDbContext<User>, IApplicationDbContext

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> User { get; set; }
        public DbSet<Session> Session { get; set; }
        public DbSet<Game> Game { get; set; }
        public DbSet<Exercise> Exercise { get; set; }
        public DbSet<GameMetricDefinition> GameMetricDefinition { get; set; }
        public DbSet<GameMetricValue> GameMetricValue { get; set; }
        public DbSet<GameTrackedBone> GameTrackedBones { get; set; }
        public DbSet<CompensationValue> CompensationValue { get; set; }
        public DbSet<BodypartDefinition> BodypartDefinition { get; set; }
        public DbSet<CompensationTypeDefinition> CompensationTypeDefinition { get; set; }
        public DbSet<PatientSettings> PatientSettings { get; set; }
        public DbSet<AffectedSideDefinition> AffectedSideDefinition { get; set; }
        public DbSet<GlobalSettings> GlobalSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Therapist)
                .WithMany()
                .HasForeignKey(u => u.TherapistId);

            modelBuilder.Entity<PatientSettings>()
                .HasOne(ps => ps.User)
                .WithOne(u => u.PatientSettings)
                .HasForeignKey<PatientSettings>(ps => ps.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PatientSettings>()
                .HasOne(ps => ps.Therapist)
                .WithMany()
                .HasForeignKey(ps => ps.TherapistId)
                .HasConstraintName("FK_PatientSettings_Therapist")
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PatientSettings>()
                .HasOne(ps => ps.AffectedSide)
                .WithMany()
                .HasForeignKey(ps => ps.AffectedSideId);

            modelBuilder.Entity<PatientSettings>()
                .Property(ps => ps.YellowCompensationUsesGlobal)
                .HasDefaultValue(false);

            modelBuilder.Entity<PatientSettings>()
                .Property(ps => ps.RedCompensationUsesGlobal)
                .HasDefaultValue(false);

            modelBuilder.Entity<PatientSettings>()
                .Property(ps => ps.ShowLogs)
                .HasDefaultValue(false);

            modelBuilder.Entity<GlobalSettings>()
                .HasOne(gs => gs.Therapist)
                .WithOne(u => u.GlobalSettings)
                .HasForeignKey<GlobalSettings>(gs => gs.TherapistId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
