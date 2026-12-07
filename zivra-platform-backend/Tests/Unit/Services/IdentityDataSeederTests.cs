using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using ZivraPlatformAPI.Extensions;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Repositories;

namespace Tests.Unit.Services
{
    [TestFixture]
    public class IdentityDataSeederTests
    {
        private const string AdminEmail = "admin@zivra.test";
        private const string AdminPassword = "Admin1!";

        private string? _originalAdminEmail;
        private string? _originalAdminPassword;
        private ServiceProvider _provider;

        [SetUp]
        public void SetUp()
        {
            _originalAdminEmail = Environment.GetEnvironmentVariable("ADMIN_EMAIL");
            _originalAdminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");

            var services = new ServiceCollection();
            services.AddLogging();
            var dbName = Guid.NewGuid().ToString();
            var dbRoot = new InMemoryDatabaseRoot();
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(dbName, dbRoot));
            services.AddIdentityCore<User>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();
            _provider = services.BuildServiceProvider();
        }

        [TearDown]
        public void TearDown()
        {
            Environment.SetEnvironmentVariable("ADMIN_EMAIL", _originalAdminEmail);
            Environment.SetEnvironmentVariable("ADMIN_PASSWORD", _originalAdminPassword);
            _provider.Dispose();
        }

        private static void SetAdminEnvVars(string? email, string? password)
        {
            Environment.SetEnvironmentVariable("ADMIN_EMAIL", email);
            Environment.SetEnvironmentVariable("ADMIN_PASSWORD", password);
        }

        private async Task SeedAsync()
        {
            using var scope = _provider.CreateScope();
            await IdentityDataSeeder.SeedAsync(scope.ServiceProvider);
        }

        private async Task<IList<User>> GetAdminsAsync()
        {
            using var scope = _provider.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            return await userManager.GetUsersInRoleAsync("Administrator");
        }

        [Test]
        public async Task SeedAsync_CreatesAllRoles()
        {
            SetAdminEnvVars(null, null);

            await SeedAsync();

            using var scope = _provider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            Assert.Multiple(() =>
            {
                Assert.That(roleManager.RoleExistsAsync("Administrator").Result, Is.True);
                Assert.That(roleManager.RoleExistsAsync("Therapist").Result, Is.True);
                Assert.That(roleManager.RoleExistsAsync("Patient").Result, Is.True);
            });
        }

        [Test]
        public async Task SeedAsync_WithEnvVars_CreatesAdminWithRole()
        {
            SetAdminEnvVars(AdminEmail, AdminPassword);

            await SeedAsync();

            var admins = await GetAdminsAsync();
            Assert.That(admins, Has.Count.EqualTo(1));
            Assert.That(admins[0].Email, Is.EqualTo(AdminEmail));
        }

        [Test]
        public async Task SeedAsync_WithoutEnvVars_SkipsAdminCreation()
        {
            SetAdminEnvVars(null, null);

            await SeedAsync();

            var admins = await GetAdminsAsync();
            Assert.That(admins, Is.Empty);
        }

        [Test]
        public async Task SeedAsync_WhenAdminAlreadyExists_DoesNotCreateAnother()
        {
            SetAdminEnvVars(AdminEmail, AdminPassword);
            await SeedAsync();

            SetAdminEnvVars("second-admin@zivra.test", AdminPassword);
            await SeedAsync();

            var admins = await GetAdminsAsync();
            Assert.That(admins, Has.Count.EqualTo(1));
            Assert.That(admins[0].Email, Is.EqualTo(AdminEmail));
        }

        [Test]
        public async Task SeedAsync_RunTwice_IsIdempotent()
        {
            SetAdminEnvVars(AdminEmail, AdminPassword);

            await SeedAsync();
            await SeedAsync();

            using var scope = _provider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            Assert.Multiple(() =>
            {
                Assert.That(context.Roles.Count(), Is.EqualTo(3));
                Assert.That(context.Users.Count(), Is.EqualTo(1));
            });
        }

        [Test]
        public async Task SeedAsync_ExistingUserWithoutRole_GetsAdminRole()
        {
            SetAdminEnvVars(AdminEmail, AdminPassword);

            using (var scope = _provider.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
                var existing = new User
                {
                    Email = AdminEmail,
                    UserName = AdminEmail,
                    FirstName = "Existing",
                    LastName = "User"
                };
                var result = await userManager.CreateAsync(existing, AdminPassword);
                Assert.That(result.Succeeded, Is.True);
            }

            await SeedAsync();

            var admins = await GetAdminsAsync();
            Assert.That(admins, Has.Count.EqualTo(1));
            Assert.That(admins[0].FirstName, Is.EqualTo("Existing"));
        }

        [Test]
        public void SeedAsync_WithInvalidPassword_Throws()
        {
            SetAdminEnvVars(AdminEmail, "weak");

            Assert.ThrowsAsync<InvalidOperationException>(SeedAsync);
        }
    }
}
