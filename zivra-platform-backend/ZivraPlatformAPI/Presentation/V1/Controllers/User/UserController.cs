// Controllers/UserController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ZivraPlatformAPI.Models.Entity;
using Microsoft.AspNetCore.Identity;
using ZivraPlatformAPI.Manager.Patient;
using ZivraPlatformAPI.Models.DTO.User;

namespace ZivraPlatformAPI.Presentation.V1.Controllers.User
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserManager<Models.Entity.User> _userManager;
        private readonly PatientManager _patientManager;

        public UserController(UserManager<Models.Entity.User> userManager, PatientManager patientManager)
        {
            _userManager = userManager;
            _patientManager = patientManager;
        }



        [HttpGet("GetAllPatients")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> GetAllPatients()
        {
            var patients = await _patientManager.GetAllByRole("Patient");
            return Ok(patients);
        }

        [HttpGet("GetAllTherapists")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> GetAllTherapists()
        {
            var therapists = await _patientManager.GetAllByRole("Therapist");
            return Ok(therapists);
        }

        [HttpPut("UpdateUser/{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> UpdateUser(string id, [FromBody] UpdateUserDTO dto)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Email = dto.Email;
            user.UserName = dto.Email;
            user.NormalizedEmail = dto.Email.ToUpper();
            user.NormalizedUserName = dto.Email.ToUpper();

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new PatientDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
            });
        }

        [HttpDelete("DeleteUser/{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok();
        }

        [HttpGet("GetProfile")]
        public async Task<ActionResult<UserProfileDTO>> GetUserProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            return Ok(new UserProfileDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
            });
        }
    }
}
