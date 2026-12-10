using GLMS.Api.Interfaces;
using GLMS.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace GLMS.Api.Controllers
{
    [ApiController]
    [Route("api/servicerequests")]
    public class ServiceRequestController : ControllerBase
    {
        private readonly IServiceRequestRepository _repository;

        public ServiceRequestController(IServiceRequestRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetServiceRequests([FromQuery] int? contractId)
        {
            if (contractId.HasValue)
            {
                var filtered = await _repository.GetByContractIdAsync(contractId.Value);
                return Ok(filtered);
            }

            var all = await _repository.GetAllAsync();
            return Ok(all);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetServiceRequest(int id)
        {
            var request = await _repository.GetByIdAsync(id);
            if (request == null)
                return NotFound();
            return Ok(request);
        }

        [HttpPost]
        public async Task<IActionResult> CreateServiceRequest(ServiceRequest request)
        {
            // Bypass navigation properties validation from incoming frontend JSON payloads
            ModelState.Remove(nameof(request.Contract));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // ✅ FIXES CS1503 & CS0029: Avoid string parsing entirely. 
            // Check against default enum assignment value and apply the enum variant directly.
            if (request.Status == default(ServiceRequestStatus))
            {
                request.Status = ServiceRequestStatus.Pending; 
            }

            try
            {
                await _repository.AddAsync(request);
                await _repository.SaveAsync();
                
                return CreatedAtAction(nameof(GetServiceRequest), new { id = request.Id }, request);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database insertion failed: {ex.InnerException?.Message ?? ex.Message}");
            }
        }
    }
}