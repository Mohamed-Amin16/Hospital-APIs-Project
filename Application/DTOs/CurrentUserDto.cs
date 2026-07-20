using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CurrentUserDto
    {
        public string Token { get; set; } = string.Empty;
        public int? ProfileId { get; set; }
    }
}
