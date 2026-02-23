using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AcademyDTOs;

namespace TakwinFC.UseCases.AcademyCases.CompleteProfileStep3Command
{
    public class CompleteProfileStep3Command : IRequest<ResponseResult<CompleteProfileStep3ResponseDto>>
    {
        public CompleteProfileStep3Dto? Dto { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}
