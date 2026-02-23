using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;

namespace TakwinFC.Infrastructure.DTOs.BranchDTOs
{
    public class BranchDto
    {
        public int Id { get; set; }                 
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int? MaxCapacity { get; set; }
        public bool IsActive { get; set; }

        public string? CreatedAtDate { get; set; }
        public string? CreatedAtTime { get; set; }

        public List<string> Facilities { get; set; } = new();
    }
}
