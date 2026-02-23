using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Data.Enums;

namespace TakwinFC.Infrastructure.RequestFeatures
{
    public class PlayerParameters : RequestParameters
    {
        public int? AcademyId { get; set; }
        public int? BranchId { get; set; }
        public int? TeamId { get; set; }
        public int? MinAge { get; set; }
        public int? MaxAge { get; set; }
        public Gender? Gender { get; set; }
        public bool? IsActive { get; set; }
        public string? Status { get; set; }
        public Position? Position { get; set; }
        public string? SearchTerm { get; set; }
    }
}
