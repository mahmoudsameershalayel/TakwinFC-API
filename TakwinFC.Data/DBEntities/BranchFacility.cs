using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;
using Takwin.Data.DBEntities.Common;

namespace TakwinFC.Data.DBEntities
{
    public class BranchFacility : AuditableEntity
    {
        public int BranchId { get; set; }
        public string Name { get; set; } = string.Empty;

        public Branch Branch { get; set; } = null!;
    }
}
