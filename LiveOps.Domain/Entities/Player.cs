using System;
using System.Collections.Generic; 
namespace LiveOps.Domain.Entities 
{ 
    public class Player
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Username { get; set; } = string.Empty;

        public string DeviceId { get; set; } = string.Empty;

        public bool IsBanned { get; set; } = false;

        public string? BanReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // --- RELATIONSHIPS ---

        public virtual ICollection<PlayerCurrency> Currencies { get; set; }
        public virtual ICollection<PlayerInventory> Inventories { get; set; }
    }
}