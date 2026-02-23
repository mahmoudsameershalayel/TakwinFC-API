using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using TakwinFC.Infrastructure.DTOs.BranchDTOs;
using TakwinFC.Infrastructure.RequestFeatures;
using TakwinFC.UseCases.BranchCases.Commands.CreateBranchCommand;
using TakwinFC.UseCases.BranchCases.Commands.DeleteBranchCommand;
using TakwinFC.UseCases.BranchCases.Commands.ToggleBranchStatusCommand;
using TakwinFC.UseCases.BranchCases.Commands.UpdateBranchCommand;
using TakwinFC.UseCases.BranchCases.Queries.GetAllBranchesQuery;
using TakwinFC.UseCases.BranchCases.Queries.GetBranchByIdQuery;

namespace TakwinFC.Controllers.AcademyAdminControllers
{
    public class BranchController : AcademyAdminBaseController
    {
        private readonly IMediator _mediator;
        public BranchController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBranch([FromBody] BranchForCreateUpdateDto dto)
        {
            var command = new CreateBranchCommand {AcademyId = AcademyId , Dto = dto };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }
        /*
        [HttpPost("{id}")]
        public async Task<IActionResult> UploadBranchImage(int id, [FromForm] BranchImageForUploadDto dto)
        {
            var command = new UploadBranchImageCommand { Id = id, Dto = dto };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }
                     */
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBranch(int id, BranchForCreateUpdateDto dto)
        {
            var command = new UpdateBranchCommand { BranchId = id, Dto = dto };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> ToggleBranchStatus(int id)
        {
            var command = new ToggleBranchStatusCommand { BranchId = id };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBranch(int id)
        {
            var command = new DeleteBranchCommand { BranchId = id };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpGet]
        [SwaggerOperation(
            Summary = "Get all Branches",
            Description = "Retrieve a list of all Branches."
        )]
        public async Task<IActionResult> GetAllBranches([FromQuery] BranchParameters parameters)
        {
            var command = new GetAllBranchesQuery { Parameters = parameters };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpGet("{id}")]
        [SwaggerOperation(
            Summary = "Get Branch by ID",
            Description = "Retrieve a single Branch by its unique identifier."
        )]
        public async Task<IActionResult> GetBranchById(int id)
        {
            var command = new GetBranchByIdQuery { BranchId = id };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }



    }
}
