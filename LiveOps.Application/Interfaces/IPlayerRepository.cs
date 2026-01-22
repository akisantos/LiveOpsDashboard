using LiveOps.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiveOps.Application.Interfaces
{
    public interface IPlayerRepository
    {
        Task<Player> CreateAsync(Player player);
        Task<Player?> GetByUsernameAsync(string username);

    }
}
