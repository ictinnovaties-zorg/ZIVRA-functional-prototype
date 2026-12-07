using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using ZivraPlatformAPI.Interfaces.Repositories;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Models.DTO;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Models.Enum;
using ZivraPlatformAPI.Presentation.V1.Mappers;
using ZivraPlatformAPI.Presentation.V1.Requests;
using ZivraPlatformAPI.Repositories;
using ZivraPlatformAPI.Services.AuthServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ZivraPlatformAPI.Presentation.V1.Controllers
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class GameController : ControllerBase
    {
        private readonly GameManager _gameManager;
        private readonly GameMetricManager _gameMetricManager;

        public GameController(GameManager gameManager, GameMetricManager gameMetricManager)
        {
            _gameManager = gameManager;
            _gameMetricManager = gameMetricManager;
        }

        [HttpGet("GetAllGames")]
        [Authorize(Roles = "Administrator,Therapist")]
        public async Task<ActionResult<ICollection<Game>>> GetAllGames(bool includePending = false)
        {
            var games = await _gameManager.GetAllGamesAsync(includePending);
            return Ok(games);
        }

        [HttpGet("GetGame/{id}")]
        [Authorize(Roles = "Administrator,Therapist, Patient")]
        public async Task<ActionResult<Game>> GetGame(int id)
        {
            var game = await _gameManager.GetGameByIdAsync(id);
            if (game == null) return NotFound();
            return Ok(game);
        }

        [HttpPost("AddGame")]
        [Authorize(Roles = "Administrator,Therapist")]
        public async Task<ActionResult<Game>> AddGame([FromBody] AddGameRequestV1 addGameRequest)
        {
            try
            {
                var game = await _gameManager.AddGameAsync(addGameRequest.ToDTO());
                return CreatedAtAction(nameof(GetGame), new { id = game.Id }, game);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while adding the game");
            }
        }

        [HttpPost("ApproveGame/{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult> ApproveGame(int id)
        {
            var success = await _gameManager.UpdateGameStatusAsync(id, GameStatus.Approved);
            if (!success) return NotFound();
            return Ok();
        }

        [HttpPost("RejectGame/{id}")]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult> RejectGame(int id)
        {
            var success = await _gameManager.UpdateGameStatusAsync(id, GameStatus.Rejected);
            if (!success) return NotFound();
            return Ok();
        }
    }
}
