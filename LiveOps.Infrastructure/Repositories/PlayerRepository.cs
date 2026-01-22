using LiveOps.Application.Interfaces;
using LiveOps.Domain.Entities;
using LiveOps.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LiveOps.Infrastructure.Repositories
{
    public class PlayerRepository : IPlayerRepository
    {
        private readonly ApplicationDbContext _context;
        public PlayerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Player> CreateAsync(Player player)
        {
            var newPlayer = await _context.Players.AddAsync(player);

            await _context.SaveChangesAsync();
            return newPlayer.Entity;

        }

        public async Task<Player?> GetByUsernameAsync(string username)
        {
            var player = await _context.Players
                .FirstOrDefaultAsync(p => p.Username == username);

            return player;
        }
    }
}
