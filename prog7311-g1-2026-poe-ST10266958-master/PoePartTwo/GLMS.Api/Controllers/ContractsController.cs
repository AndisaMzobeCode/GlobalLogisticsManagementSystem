using GLMS.Api.Interfaces;
using GLMS.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContractsController : ControllerBase
    {
        private readonly IContractRepository _repository;

        public ContractsController(IContractRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetContracts(
            [FromQuery] string? status,
            [FromQuery] string? region)
        {
            var contracts = await _repository.GetAllAsync();

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<ContractStatus>(status, true, out var parsedStatus))
                contracts = contracts.Where(c => c.Status == parsedStatus);

            if (!string.IsNullOrEmpty(region))
                contracts = contracts.Where(c => c.Client?.Region?.ToLower() == region.ToLower());

            return Ok(contracts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetContract(int id)
        {
            var contract = await _repository.GetByIdAsync(id);

            if (contract == null)
                return NotFound();

            return Ok(contract);
        }

        [HttpPost]
        public async Task<IActionResult> CreateContract(Contract contract)
        {
            await _repository.AddAsync(contract);

            await _repository.SaveAsync();

            return CreatedAtAction(
                nameof(GetContract),
                new { id = contract.Id },
                contract);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var contract = await _repository.GetByIdAsync(id);

            if (contract == null)
                return NotFound();

            if (!Enum.TryParse<ContractStatus>(status, true, out var parsedStatus))
                return BadRequest("Invalid status value.");

            contract.Status = parsedStatus;

            await _repository.SaveAsync();

            return NoContent();
        }
    }
}