using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AcademyDTOs;

namespace TakwinFC.UseCases.AcademyCases.CompleteProfileStep1Command
{
    public class CompleteProfileStep1Command : IRequest<ResponseResult<CompleteProfileStep1ResponseDto>>
    {
        public CompleteProfileStep1Dto? Dto { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}
