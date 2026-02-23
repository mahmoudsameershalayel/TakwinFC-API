using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AcademyDTOs;

namespace TakwinFC.UseCases.AcademyCases.CompleteProfileStep5Command
{
    public class CompleteProfileStep5Command : IRequest<ResponseResult<CompleteProfileStep5ResponseDto>>
    {
        public CompleteProfileStep5Dto? Dto { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}
