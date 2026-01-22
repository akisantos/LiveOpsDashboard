using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiveOps.Domain.Entities
{
    public class PlayerCurrency
    {
        public int Id { get; set; }
        public Guid PlayerId { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
        public int Amount { get; set; } = 0;
    }
}
