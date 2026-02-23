using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Takwin.Data.DBEntities;

namespace TakwinFC.Contracts.CoachRepositories
{
    public interface ICoachRepository 
    {
        Task<int> GetCurrentCoachesByAcademyId(int academyId);
        Task<Coach?> GetCoachById(int id);
    }
}
