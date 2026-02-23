using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using TakwinFC.Infrastructure.DTOs.TeamDTOs;
using TakwinFC.Infrastructure.RequestFeatures;
using TakwinFC.UseCases.TeamCases.Commands.CreateTeamCommand;
using TakwinFC.UseCases.TeamCases.Commands.DeleteTeamCommand;
using TakwinFC.UseCases.TeamCases.Commands.ToggleTeamStatusCommand;
using TakwinFC.UseCases.TeamCases.Commands.UpdateTeamCommand;
using TakwinFC.UseCases.TeamCases.Queries.GetAllTeamsQuery;
using TakwinFC.UseCases.TeamCases.Queries.GetTeamByIdQuery;
using TakwinFC.UseCases.TeamCases.Queries.GetTeamsByBranchQuery;

namespace TakwinFC.Controllers.AcademyAdminControllers
{
    public class TeamController : AcademyAdminBaseController
    {
        private readonly IMediator _mediator;

        public TeamController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [SwaggerOperation(
            Summary = "Get all Teams",
            Description = "Retrieve a paginated list of all teams with optional filtering by branch, status, and search term."
        )]
        public async Task<IActionResult> GetAllTeams([FromQuery] TeamParameters parameters)
        {
            var query = new GetAllTeamsQuery { Parameters = parameters };
            var result = await _mediator.Send(query);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpGet("{id}")]
        [SwaggerOperation(
            Summary = "Get Team by ID",
            Description = "Retrieve a single team by its unique identifier."
        )]
        public async Task<IActionResult> GetTeamById(int id)
        {
            var query = new GetTeamByIdQuery { TeamId = id };
            var result = await _mediator.Send(query);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpGet("branch/{branchId}")]
        [SwaggerOperation(
            Summary = "Get Teams by Branch",
            Description = "Retrieve all teams for a specific branch."
        )]
        public async Task<IActionResult> GetTeamsByBranch(int branchId)
        {
            var query = new GetTeamsByBranchQuery { BranchId = branchId };
            var result = await _mediator.Send(query);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost]
        [SwaggerOperation(
            Summary = "Create Team",
            Description = "Create a new team with all required details."
        )]
        public async Task<IActionResult> CreateTeam([FromBody] TeamForCreateDto dto)
        {
            var command = new CreateTeamCommand { AcademyId = AcademyId, Dto = dto };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPut("{id}")]
        [SwaggerOperation(
            Summary = "Update Team",
            Description = "Update an existing team. All fields are optional for partial updates."
        )]
        public async Task<IActionResult> UpdateTeam(int id, [FromBody] TeamForUpdateDto dto)
        {
            var command = new UpdateTeamCommand { TeamId = id, Dto = dto };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(
            Summary = "Delete Team",
            Description = "Delete a team. Only allowed if the team has no active players."
        )]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            var command = new DeleteTeamCommand { TeamId = id };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPatch("{id}/toggle-status")]
        [SwaggerOperation(
            Summary = "Toggle Team Status",
            Description = "Toggle team status between active and inactive."
        )]
        public async Task<IActionResult> ToggleTeamStatus(int id)
        {
            var command = new ToggleTeamStatusCommand { TeamId = id };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }
    }
}
