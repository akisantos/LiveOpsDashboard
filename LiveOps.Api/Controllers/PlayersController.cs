using LiveOps.Application.DTOs; // Nhớ using cái DTO
using LiveOps.Application.Interfaces;
using LiveOps.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LiveOps.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlayersController : ControllerBase
    {
        
        private readonly IPlayerRepository _playerRepository;

        public PlayersController(IPlayerRepository playerRepository)
        {
            _playerRepository = playerRepository;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePlayer([FromBody] CreatePlayerRequest request)
        {
            // 1. Validate logic nghiệp vụ
            var existingPlayer = await _playerRepository.GetByUsernameAsync(request.Username);
            if (existingPlayer != null)
            {
                return Conflict(new { message = $"Username '{request.Username}' already exists." });
            }

            // 2. Mapping DTO -> Entity
            var newPlayer = new Player
            {
                Username = request.Username
            };

            // 3. Gọi Repo lưu xuống DB
            var createdPlayer = await _playerRepository.CreateAsync(newPlayer);

            // 4. Trả về 201 Created kèm link lấy thông tin chi tiết
            return CreatedAtAction(nameof(CreatePlayer), new { id = createdPlayer.Id }, createdPlayer);
        }
    }
}