using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AuthDTOs;

namespace TakwinFC.UseCases.AuthCases.ForgotPasswordCommand
{
    public class ForgotPasswordCommand : IRequest<ResponseResult<bool>>
    {
        public ForgotPasswordDto Dto { get; set; }
    }
}
