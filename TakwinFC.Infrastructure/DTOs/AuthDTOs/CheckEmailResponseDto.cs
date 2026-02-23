using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TakwinFC.Infrastructure.DTOs.AuthDTOs
{
    public class CheckEmailResponseDto
    {
        public bool Available { get; set; }
        public string? Message { get; set; }
    }
}
