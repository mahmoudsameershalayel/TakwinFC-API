using MediatR;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AuthDTOs;

namespace TakwinFC.UseCases.AuthCases.LoginCommand;

public class LoginCommand : IRequest<ResponseResult<LoginResponseDto>>
{
    public LoginDto Dto { get; set; } = new();
}
