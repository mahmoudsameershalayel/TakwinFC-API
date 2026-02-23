using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AcademyDTOs;

namespace TakwinFC.UseCases.AcademyCases.CompleteProfileStep2Command
{
    public class CompleteProfileStep2Command : IRequest<ResponseResult<CompleteProfileStep2ResponseDto>>
    {
        public CompleteProfileStep2Dto? Dto { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}
