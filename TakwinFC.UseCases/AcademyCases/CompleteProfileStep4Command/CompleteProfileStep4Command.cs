using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AcademyDTOs;

namespace TakwinFC.UseCases.AcademyCases.CompleteProfileStep4Command
{
    public class CompleteProfileStep4Command : IRequest<ResponseResult<CompleteProfileStep4ResponseDto>>
    {
        public CompleteProfileStep4Dto? Dto { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}
