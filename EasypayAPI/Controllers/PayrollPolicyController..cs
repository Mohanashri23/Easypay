using Asp.Versioning;
using EasypayAPI.Data;
using EasypayAPI.DTOs;
using EasypayAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EasypayAPI.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class PayrollPolicyController : ControllerBase
    {
        private readonly EasypayDbContext _context;

        public PayrollPolicyController(
            EasypayDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/PayrollPolicy
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var policies = await _context
                    .PayrollPolicies
                    .OrderBy(p => p.PolicyType)
                    .ToListAsync();

                return Ok(new { data = policies });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to get policies",
                    error = ex.Message
                });
            }
        }

        // GET: api/v1/PayrollPolicy/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var policy = await _context
                    .PayrollPolicies
                    .FindAsync(id);

                if (policy == null)
                    return NotFound(new
                    {
                        message = "Policy not found"
                    });

                return Ok(policy);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to get policy",
                    error = ex.Message
                });
            }
        }

        // POST: api/v1/PayrollPolicy
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] PayrollPolicyCreateDto dto)
        {
            try
            {
                var policy = new PayrollPolicy
                {
                    PolicyName = dto.PolicyName,
                    PolicyType = dto.PolicyType,
                    Percentage = dto.Percentage,
                    IsActive = dto.IsActive,
                    CreatedBy = dto.CreatedBy,
                    CreatedAt = DateTime.Now
                };

                _context.PayrollPolicies.Add(policy);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Policy created successfully",
                    policyId = policy.PolicyId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to create policy",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        // PUT: api/v1/PayrollPolicy/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] PayrollPolicyCreateDto dto)
        {
            try
            {
                var policy = await _context
                    .PayrollPolicies
                    .FindAsync(id);

                if (policy == null)
                    return NotFound(new
                    {
                        message = "Policy not found"
                    });

                policy.PolicyName = dto.PolicyName;
                policy.PolicyType = dto.PolicyType;
                policy.Percentage = dto.Percentage;
                policy.IsActive = dto.IsActive;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Policy updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to update policy",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        // DELETE: api/v1/PayrollPolicy/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var policy = await _context
                    .PayrollPolicies
                    .FindAsync(id);

                if (policy == null)
                    return NotFound(new
                    {
                        message = "Policy not found"
                    });

                policy.IsActive = false;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Policy deactivated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to delete policy",
                    error = ex.Message
                });
            }
        }
    }
}