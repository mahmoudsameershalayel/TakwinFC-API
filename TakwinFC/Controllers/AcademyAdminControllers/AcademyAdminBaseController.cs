using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TakwinFC.Controllers.AcademyAdminControllers
{
    [Route("TakwinFCAPI/AcademyAdmin/[controller]/[action]")]
    [Authorize(Roles = "AcademyAdmin")]
    [ApiController]
    public class AcademyAdminBaseController : ControllerBase
    {
        protected int AcademyId =>
    int.Parse(User.FindFirst("academyId")?.Value
              ?? throw new UnauthorizedAccessException("AcademyId not found in token"));
    }
}
