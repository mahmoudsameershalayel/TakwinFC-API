using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Takwin.Data.DBEntities;
using TakwinFC.Infrastructure.RequestFeatures;

namespace TakwinFC.Contracts.AcademyRepositories
{
    public interface IAcademyRepository 
    {
        Task<PagedList<Academy>> GetAllAcademiesAsync(AcademyParameters parameters);
        Task<Academy> GetAcademyById(int id);
        Task<Academy> GetAcademyByIdWithDetails(int id);
        Task<bool> AcademyExists(int id);
        void CreateAcademy(Academy academy);
        void DeleteAcademy(Academy academy);
        void UpdateAcademy(Academy academy);
    }
}
