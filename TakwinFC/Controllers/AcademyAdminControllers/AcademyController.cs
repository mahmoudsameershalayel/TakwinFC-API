using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TakwinFC.Infrastructure.DTOs.AcademyDTOs;
using TakwinFC.UseCases.AcademyCases.CompleteProfileStep1Command;
using TakwinFC.UseCases.AcademyCases.CompleteProfileStep2Command;
using TakwinFC.UseCases.AcademyCases.CompleteProfileStep3Command;
using TakwinFC.UseCases.AcademyCases.CompleteProfileStep4Command;
using TakwinFC.UseCases.AcademyCases.CompleteProfileStep5Command;

namespace TakwinFC.Controllers.AcademyAdminControllers
{
    public class AcademyController : AcademyAdminBaseController
    {
        private readonly IMediator _mediator;

        public AcademyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CompleteProfileStep1([FromBody] CompleteProfileStep1Dto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var command = new CompleteProfileStep1Command
            {
                Dto = dto,
                UserId = userId
            };

            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost]
        public async Task<IActionResult> CompleteProfileStep2([FromBody] CompleteProfileStep2Dto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var command = new CompleteProfileStep2Command
            {
                Dto = dto,
                UserId = userId
            };

            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost]
        public async Task<IActionResult> CompleteProfileStep3([FromBody] CompleteProfileStep3Dto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var command = new CompleteProfileStep3Command
            {
                Dto = dto,
                UserId = userId
            };

            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost]
        public async Task<IActionResult> CompleteProfileStep4([FromForm] CompleteProfileStep4Dto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var command = new CompleteProfileStep4Command
            {
                Dto = dto,
                UserId = userId
            };

            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost]
        public async Task<IActionResult> CompleteProfileStep5([FromBody] CompleteProfileStep5Dto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var command = new CompleteProfileStep5Command
            {
                Dto = dto,
                UserId = userId
            };

            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }
    }
}
