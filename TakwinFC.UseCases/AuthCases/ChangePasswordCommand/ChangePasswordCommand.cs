using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AuthDTOs;
using TakwinFC.Infrastructure.Helpers;

namespace TakwinFC.UseCases.AuthCases.ChangePasswordCommand
{
    public class ChangePasswordCommand : IRequest<ResponseResult<bool>>
    {
        public ChangePasswordDto Dto { get; set; } = null!;
    }
}
