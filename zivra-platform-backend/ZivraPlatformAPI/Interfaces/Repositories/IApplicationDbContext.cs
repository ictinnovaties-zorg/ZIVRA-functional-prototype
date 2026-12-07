using Microsoft.EntityFrameworkCore;
using ZivraPlatformAPI.Models.Entity;

namespace ZivraPlatformAPI.Interfaces.Repositories
{
    public interface IApplicationDbContext : IDisposable
    {
        public DbSet<User> User { get; set; }
        public DbSet<Session> Session { get; set; }
        public DbSet<Game> Game { get; set; }
        public DbSet<Exercise> Exercise { get; set; }
        public DbSet<GameMetricDefinition> GameMetricDefinition { get; set; }
        public DbSet<GameMetricValue> GameMetricValue { get; set; }
    }
}
