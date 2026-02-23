using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;
using TakwinFC.Infrastructure.RequestFeatures;
using TakwinFC.UseCases.PlayerCases.Commands.CreatePlayerCommand;
using TakwinFC.UseCases.PlayerCases.Commands.DeletePlayerCommand;
using TakwinFC.UseCases.PlayerCases.Commands.UpdatePlayerCommand;
using TakwinFC.UseCases.PlayerCases.Commands.UploadPlayerDocumentCommand;
using TakwinFC.UseCases.PlayerCases.Commands.UploadPlayerPhotoCommand;
using TakwinFC.UseCases.PlayerCases.Queries.GetAllPlayersQuery;
using TakwinFC.UseCases.PlayerCases.Queries.GetPlayerByIdQuery;
using TakwinFC.UseCases.PlayerCases.Queries.GetPlayersByTeamQuery;

namespace TakwinFC.Controllers.AcademyAdminControllers
{
    public class PlayerController : AcademyAdminBaseController
    {
        private readonly IMediator _mediator;

        public PlayerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [SwaggerOperation(
            Summary = "Get all Players",
            Description = "Retrieve a paginated list of all players with optional filtering by team, status, and search term."
        )]
        public async Task<IActionResult> GetAllPlayers([FromQuery] PlayerParameters parameters)
        {
            var query = new GetAllPlayersQuery { Parameters = parameters, AcademyId = AcademyId };
            var result = await _mediator.Send(query);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpGet("{id}")]
        [SwaggerOperation(
            Summary = "Get Player by ID",
            Description = "Retrieve a single player by their unique identifier with full details including guardians and documents."
        )]
        public async Task<IActionResult> GetPlayerById(int id)
        {
            var query = new GetPlayerByIdQuery { PlayerId = id };
            var result = await _mediator.Send(query);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpGet("team/{teamId}")]
        [SwaggerOperation(
            Summary = "Get Players by Team",
            Description = "Retrieve all players assigned to a specific team."
        )]
        public async Task<IActionResult> GetPlayersByTeam(int teamId)
        {
            var query = new GetPlayersByTeamQuery { TeamId = teamId };
            var result = await _mediator.Send(query);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost]
        [SwaggerOperation(
            Summary = "Register new Player",
            Description = "Register a new player with all required details including guardians. An email notification will be sent to the primary guardian."
        )]
        public async Task<IActionResult> CreatePlayer([FromBody] PlayerForCreateDto dto)
        {
            var command = new CreatePlayerCommand { AcademyId = AcademyId, Dto = dto };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPut("{id}")]
        [SwaggerOperation(
            Summary = "Update Player",
            Description = "Update an existing player's information. All fields are optional for partial updates."
        )]
        public async Task<IActionResult> UpdatePlayer(int id, [FromBody] PlayerForUpdateDto dto)
        {
            var command = new UpdatePlayerCommand { PlayerId = id, Dto = dto };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(
            Summary = "Delete Player",
            Description = "Delete a player. Only allowed if the player has no active team assignments."
        )]
        public async Task<IActionResult> DeletePlayer(int id)
        {
            var command = new DeletePlayerCommand { PlayerId = id };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost("{id}/upload-photo")]
        [SwaggerOperation(
            Summary = "Upload Player Photo",
            Description = "Upload a player's photo. Only image files (jpg, jpeg, png, gif) up to 2MB are allowed."
        )]
        public async Task<IActionResult> UploadPlayerPhoto(int id, [FromForm] IFormFile photo)
        {
            var command = new UploadPlayerPhotoCommand { PlayerId = id, Photo = photo };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost("{id}/upload-document")]
        [SwaggerOperation(
            Summary = "Upload Player Document",
            Description = "Upload a player document (PDF only, up to 5MB). Document type: 1=BirthCertificate, 2=MedicalCertificate, 3=ParentID, 4=Other."
        )]
        public async Task<IActionResult> UploadPlayerDocument(int id, [FromForm] IFormFile file, [FromForm] int documentType)
        {
            var command = new UploadPlayerDocumentCommand
            {
                PlayerId = id,
                File = file,
                DocumentType = documentType
            };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }
    }
}
