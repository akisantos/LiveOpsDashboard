using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiveOps.Domain.Entities
{
    public class PlayerInventory
    {
        public int Id { get; set; }
        public Guid PlayerId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; } = 0;
        public virtual Player? Player { get; set; }
        public virtual GameItem? Item { get; set; }
    }
}
