using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Infrastructure.DTOs.AuthDTOs;
using TakwinFC.UseCases.AuthCases.ChangePasswordCommand;
using TakwinFC.UseCases.AuthCases.ForgotPasswordCommand;
using TakwinFC.UseCases.AuthCases.LoginCommand;
using TakwinFC.UseCases.AuthCases.RegisterUserCommand;
using TakwinFC.UseCases.AuthCases.ResetPasswordCommand;
using TakwinFC.UseCases.VerifyEmailCommand;

namespace TakwinFC.Controllers
{
    public class AuthController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly ITokenService _tokenService;
        public AuthController(IMediator mediator , ITokenService tokenService)
        {
            _mediator = mediator;
        _tokenService = tokenService;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _mediator.Send(new LoginCommand { Dto = dto });
            return StatusCode((int)result.Result.Code, result);
        }


        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
            var result = await _mediator.Send(new RegisterUserCommand { Dto = dto });
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailDto dto)
        {
            var result = await _mediator.Send(new VerifyEmailCommand { Dto = dto });
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var result = await _mediator.Send(new ForgotPasswordCommand { Dto = dto });
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var result = await _mediator.Send(new ResetPasswordCommand { Dto = dto });
            return StatusCode((int)result.Result.Code, result);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var result = await _mediator.Send(new ChangePasswordCommand { Dto = dto });
            return StatusCode((int)result.Result.Code, result);
        }
    }
}
