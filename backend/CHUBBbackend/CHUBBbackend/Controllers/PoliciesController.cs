using CHUBBbackend.Api.Contracts;
using CHUBBbackend.Api.Mapping;
using CHUBBbackend.Application;
using CHUBBbackend.Domain;
using Microsoft.AspNetCore.Mvc;

namespace CHUBBbackend.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PoliciesController : ControllerBase
    {
        private readonly IPolicyDashboardService _policyService;

        public PoliciesController(IPolicyDashboardService policyService)
        {
            _policyService = policyService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedPolicyResponse>> Get(
            [FromQuery] PolicyListQueryParameters query, CancellationToken cancellationToken)
        {
            if (!TryValidate(query, out string? error))
                return BadRequest(new { error });

            PagedResult<Policy> result = await _policyService.GetPoliciesAsync(
                PolicyMapper.ToFilter(query), PolicyMapper.ToSort(query), query.Page, query.Size, cancellationToken);

            return Ok(PolicyMapper.ToResponse(result));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PolicyResponse>> GetSingleRecord(Guid id, CancellationToken cancellationToken)
        {
            Policy? policy = await _policyService.GetPolicyByIdAsync(id, cancellationToken);

            if (policy is null)
                return NotFound();

            return Ok(PolicyMapper.ToResponse(policy));
        }

        [HttpPatch]
        [Route("flag")]
        public async Task<ActionResult<bool>> Patch([FromBody] FlagRequest request, CancellationToken cancellationToken)
        {
            bool status = await _policyService.FlagPoliciesAsync(request.Ids, request.Flag, cancellationToken);

            return Ok(status);
        }

        [HttpGet]
        [Route("summary")]
        public async Task<ActionResult<PolicySummaryResponse>> GetSummary(
            [FromQuery] PolicyListQueryParameters query, CancellationToken cancellationToken)
        {
            if (!TryValidate(query, out string? error))
                return BadRequest(new { error });

            PolicySummary summary = await _policyService.GetSummaryAsync(PolicyMapper.ToFilter(query), cancellationToken);

            return Ok(PolicyMapper.ToResponse(summary));
        }

        private static bool TryValidate(PolicyListQueryParameters query, out string? error)
        {
            if (!string.IsNullOrWhiteSpace(query.Status) && !Policy.TryParseStatus(query.Status, out _))
            {
                error = $"Invalid status '{query.Status}'. Allowed values: Active, Expired, Pending, Cancelled.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(query.LineOfBusiness) && !Policy.TryParseLineOfBusiness(query.LineOfBusiness, out _))
            {
                error = $"Invalid lineOfBusiness '{query.LineOfBusiness}'. Allowed values: Property, Casualty, A&H, Marine.";
                return false;
            }

            error = null;
            return true;
        }
    }
}
