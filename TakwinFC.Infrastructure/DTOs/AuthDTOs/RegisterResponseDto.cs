using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TakwinFC.Infrastructure.DTOs.AuthDTOs
{
    public class RegisterResponseDto
    {
        public string? UserId { get; set; }
        public string? Email { get; set; }
        public bool RequiresEmailVerification { get; set; }
    }
}
