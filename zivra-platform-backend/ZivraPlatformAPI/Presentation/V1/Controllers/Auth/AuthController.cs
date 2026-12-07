using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ZivraPlatformAPI.Attributes;
using ZivraPlatformAPI.Manager.Setting;
using ZivraPlatformAPI.Models.DTO;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Services.AuthServices;

namespace ZivraPlatformAPI.Presentation.V1.Controllers
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<Models.Entity.User> _userManager;
        private readonly SettingManager _settingManager;
        private readonly IConfiguration _config;
        private readonly SignInManager<Models.Entity.User> _signInManager;
        private readonly JwtService _jwtService;

        public AuthController(UserManager<Models.Entity.User> userManager, SignInManager<Models.Entity.User> signInManager, IConfiguration config, JwtService jwtService, SettingManager settingManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _settingManager = settingManager;
            _config = config;
            _jwtService = jwtService;
        }

        [HttpPost("register/patient")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> RegisterPatient([FromBody] RegisterDTO request)
        {
            return await RegisterUser(request, "Patient");
        }

        [HttpPost("register/therapist")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> RegisterTherapist([FromBody] RegisterDTO request)
        {
            return await RegisterUser(request, "Therapist");
        }

        [HttpPost("register/administrator")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> RegisterAdministrator([FromBody] RegisterDTO request)
        {
            return await RegisterUser(request, "Administrator");
        }

        private async Task<IActionResult> RegisterUser(RegisterDTO request, string role)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return BadRequest(new { Message = "Username already exists" });
            }

            var user = new Models.Entity.User
            {
                Email = request.Email,
                UserName = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            await _userManager.AddToRoleAsync(user, role);

            if (role == "Therapist")
            {
                await _settingManager.CreateGlobalSettingsForTherapistAsync(user.Id);
            }

            return Ok(new { Message = "Registration successful!" });
        }


        /// <summary>
        /// Authenticate a user.
        /// </summary>
        /// <remarks>
        /// Use this endpoint to obtain the Bearer token required for all requests to the ZIVRA platform.
        ///
        /// **Security Note:**
        /// After receiving the token, include it in the HTTP Header of subsequent requests:
        /// `Authorization: Bearer {your_token}`
        /// </remarks>
        /// <param name="loginRequest">The user's email and password.</param>
        /// <response code="200">Authentication successful. Returns the JWT token.</response>
        /// <response code="401">Unauthorized: Invalid email or password.</response>
        [HttpPost("login")]
        [IncludeInZGDS("1.0")]
        [Tags("Auth")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            var user = await _userManager.FindByEmailAsync(loginRequest.Email);
            if (user == null || !(await _userManager.CheckPasswordAsync(user, loginRequest.Password)))
                return Unauthorized(new { Message = "Invalid Credentials" });

            var token = await _jwtService.GenerateJwtToken(user);
            return Ok(new { Token = token });
        }
    }
}
