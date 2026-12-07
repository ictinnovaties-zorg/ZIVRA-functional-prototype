using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using ZivraPlatformAPI.Presentation.V1.Controllers;

namespace Tests.Unit.Controller
{
    [TestFixture]
    public class AuthControllerAuthorizationTests
    {
        [TestCase(nameof(AuthController.RegisterPatient))]
        [TestCase(nameof(AuthController.RegisterTherapist))]
        [TestCase(nameof(AuthController.RegisterAdministrator))]
        public void RegisterEndpoint_RequiresAdministratorRole(string actionName)
        {
            var attribute = typeof(AuthController).GetMethod(actionName)!
                .GetCustomAttribute<AuthorizeAttribute>();

            Assert.That(attribute, Is.Not.Null,
                $"{actionName} must be protected with [Authorize]");
            Assert.That(attribute!.Roles, Is.EqualTo("Administrator"),
                $"{actionName} must require the Administrator role");
        }

        [Test]
        public void Login_RemainsAnonymous()
        {
            var loginMethod = typeof(AuthController).GetMethod(nameof(AuthController.Login))!;

            Assert.Multiple(() =>
            {
                Assert.That(loginMethod.GetCustomAttribute<AuthorizeAttribute>(), Is.Null,
                    "Login must stay accessible without authentication");
                Assert.That(typeof(AuthController).GetCustomAttribute<AuthorizeAttribute>(), Is.Null,
                    "AuthController must not have a class-level [Authorize]");
            });
        }
    }
}
