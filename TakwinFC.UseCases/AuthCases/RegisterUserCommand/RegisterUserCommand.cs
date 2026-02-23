using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Infrastructure.DomainEntities;
using TakwinFC.Infrastructure.DTOs.AuthDTOs;

namespace TakwinFC.UseCases.AuthCases.RegisterUserCommand
{
    public class RegisterUserCommand : IRequest<ResponseResult<RegisterResponseDto>>
    {
        public RegisterUserDto? Dto { get; set; }
    }
}
