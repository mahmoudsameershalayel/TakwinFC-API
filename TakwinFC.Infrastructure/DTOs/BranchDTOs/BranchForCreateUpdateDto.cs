using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;

namespace TakwinFC.Infrastructure.DTOs.BranchDTOs
{
    public class BranchForCreateUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }

        // Matches "capacity"
        public int? Capacity { get; set; }

        public string? City { get; set; }
        public string? Country { get; set; }
        public string? District { get; set; }

        public List<string> Facilities { get; set; } = new();

        public bool IsActive { get; set; } = true;

        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }
}
