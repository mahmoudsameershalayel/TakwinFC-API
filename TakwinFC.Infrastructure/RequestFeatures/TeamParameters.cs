using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TakwinFC.Infrastructure.RequestFeatures
{
    public class TeamParameters : RequestParameters
    {
        public int? BranchId { get; set; }
        public bool? IsActive { get; set; }
        public string? Status { get; set; }
        public string? SearchTerm { get; set; }
    }
}