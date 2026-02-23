using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using TakwinFC.Infrastructure.DTOs.SubscriptionDTOs;
using TakwinFC.Infrastructure.RequestFeatures;
using TakwinFC.UseCases.SubscriptionCases.Commands.CancelSubscriptionCommand;
using TakwinFC.UseCases.SubscriptionCases.Commands.ChangePlanCommand;
using TakwinFC.UseCases.SubscriptionCases.Commands.RenewSubscriptionCommand;
using TakwinFC.UseCases.SubscriptionCases.Commands.ToggleAutoRenewalCommand;
using TakwinFC.UseCases.SubscriptionCases.Queries.GetAvailablePlansQuery;
using TakwinFC.UseCases.SubscriptionCases.Queries.GetCurrentSubscriptionQuery;
using TakwinFC.UseCases.SubscriptionCases.Queries.GetInvoicesQuery;
using TakwinFC.UseCases.SubscriptionCases.Queries.GetUsageStatisticsQuery;

namespace TakwinFC.Controllers.AcademyAdminControllers
{
    public class SubscriptionController : AcademyAdminBaseController
    {
        private readonly IMediator _mediator;

        public SubscriptionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [SwaggerOperation(
            Summary = "Get current subscription",
            Description = "Retrieve the current subscription details for the academy."
        )]
        public async Task<IActionResult> GetCurrent()
        {
            var query = new GetCurrentSubscriptionQuery { AcademyId = AcademyId };
            var result = await _mediator.Send(query);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpGet]
        [SwaggerOperation(
            Summary = "Get available subscription plans",
            Description = "Retrieve a list of all available subscription plans."
        )]
        public async Task<IActionResult> GetPlans()
        {
            var query = new GetAvailablePlansQuery();
            var result = await _mediator.Send(query);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpGet]
        [SwaggerOperation(
            Summary = "Get usage statistics",
            Description = "Retrieve current usage statistics against subscription limits."
        )]
        public async Task<IActionResult> GetUsage()
        {
            var query = new GetUsageStatisticsQuery { AcademyId = AcademyId };
            var result = await _mediator.Send(query);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpGet]
        [SwaggerOperation(
            Summary = "Get subscription invoices",
            Description = "Retrieve a paginated list of subscription invoices."
        )]
        public async Task<IActionResult> GetInvoices([FromQuery] RequestParameters parameters)
        {
            var query = new GetInvoicesQuery { AcademyId = AcademyId, Parameters = parameters };
            var result = await _mediator.Send(query);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost]
        [SwaggerOperation(
            Summary = "Change subscription plan",
            Description = "Change the current subscription plan to a new one."
        )]
        public async Task<IActionResult> ChangePlan([FromBody] ChangePlanRequestDto dto)
        {
            var command = new ChangePlanCommand { AcademyId = AcademyId, Dto = dto };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost]
        [SwaggerOperation(
            Summary = "Renew subscription",
            Description = "Renew the current subscription for another billing cycle."
        )]
        public async Task<IActionResult> Renew()
        {
            var command = new RenewSubscriptionCommand { AcademyId = AcademyId };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPost]
        [SwaggerOperation(
            Summary = "Cancel subscription",
            Description = "Cancel the current subscription."
        )]
        public async Task<IActionResult> Cancel()
        {
            var command = new CancelSubscriptionCommand { AcademyId = AcademyId };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpPatch]
        [SwaggerOperation(
            Summary = "Toggle auto-renewal",
            Description = "Enable or disable auto-renewal for the subscription."
        )]
        public async Task<IActionResult> ToggleAutoRenewal([FromBody] ToggleAutoRenewalRequestDto dto)
        {
            var command = new ToggleAutoRenewalCommand { AcademyId = AcademyId, Dto = dto };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.Result.Code, result);
        }

        [HttpGet("{invoiceId}")]
        [SwaggerOperation(
            Summary = "Download invoice",
            Description = "Download a subscription invoice as PDF."
        )]
        public async Task<IActionResult> DownloadInvoice(int invoiceId)
        {
            var invoice = await _mediator.Send(new GetInvoicesQuery { AcademyId = AcademyId, Parameters = new RequestParameters() });

            if (invoice.Data == null)
            {
                return NotFound();
            }

            var invoiceItem = invoice.Data.Items.FirstOrDefault(i => i.Id == invoiceId);
            if (invoiceItem == null)
            {
                return NotFound();
            }

            // Placeholder: Return a simple PDF response
            // In production, this should generate or fetch the actual PDF file
            var placeholderBytes = System.Text.Encoding.UTF8.GetBytes("Invoice PDF Placeholder");
            return File(placeholderBytes, "application/pdf", $"invoice-{invoiceItem.InvoiceNumber}.pdf");
        }
    }
}
