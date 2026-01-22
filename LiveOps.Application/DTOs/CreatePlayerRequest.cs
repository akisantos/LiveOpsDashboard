using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiveOps.Application.DTOs
{
    public class CreatePlayerRequest
    {
        [Required, MaxLength(50)]
        public string Username { get; set; }
    }
}
