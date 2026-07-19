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
    public class BenefitController : ControllerBase
    {
        private readonly EasypayDbContext _context;

        public BenefitController(
            EasypayDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/benefit
        [HttpGet]
        [Authorize(Roles = "Admin,PayrollProcessor")]
        public async Task<IActionResult> GetAll(
            [FromQuery] PaginationDto pagination,
            [FromQuery] string? search = null,
            [FromQuery] string? status = null,
            [FromQuery] string? benefitType = null)
        {
            try
            {
                var query = _context.Benefits
                    .Include(b => b.Employee)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(search))
                    query = query.Where(b =>
                        b.Employee!.FirstName
                            .Contains(search) ||
                        b.Employee.LastName
                            .Contains(search));

                if (!string.IsNullOrEmpty(status))
                    query = query.Where(b =>
                        b.Status == status);

                if (!string.IsNullOrEmpty(benefitType))
                    query = query.Where(b =>
                        b.BenefitType == benefitType);

                var totalRecords = await query
                    .CountAsync();
                var totalPages = (int)Math.Ceiling(
                    totalRecords /
                    (double)pagination.PageSize);

                var benefits = await query
                    .Skip((pagination.PageNumber - 1)
                        * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .Select(b => new BenefitResponseDto
                    {
                        BenefitId = b.BenefitId,
                        EmployeeId = b.EmployeeId,
                        EmployeeName = b.Employee!
                            .FirstName + " " +
                            b.Employee.LastName,
                        BenefitType = b.BenefitType,
                        Amount = b.Amount,
                        Description = b.Description,
                        EffectiveDate = b.EffectiveDate,
                        EndDate = b.EndDate,
                        Status = b.Status
                    })
                    .ToListAsync();

                return Ok(new
                    PagedResponseDto<BenefitResponseDto>
                {
                    Data = benefits,
                    PageNumber = pagination.PageNumber,
                    PageSize = pagination.PageSize,
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    HasNextPage = pagination.PageNumber
                        < totalPages,
                    HasPreviousPage =
                        pagination.PageNumber > 1
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to get benefits",
                    error = ex.Message
                });
            }
        }

        // GET: api/v1/benefit/employee/{id}
        [HttpGet("employee/{id}")]
        public async Task<IActionResult> GetByEmployee(
            int id,
            [FromQuery] PaginationDto pagination)
        {
            try
            {
                var query = _context.Benefits
                    .Include(b => b.Employee)
                    .Where(b => b.EmployeeId == id);

                var totalRecords = await query
                    .CountAsync();
                var totalPages = (int)Math.Ceiling(
                    totalRecords /
                    (double)pagination.PageSize);

                var benefits = await query
                    .Skip((pagination.PageNumber - 1)
                        * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .Select(b => new BenefitResponseDto
                    {
                        BenefitId = b.BenefitId,
                        EmployeeId = b.EmployeeId,
                        EmployeeName = b.Employee!
                            .FirstName + " " +
                            b.Employee.LastName,
                        BenefitType = b.BenefitType,
                        Amount = b.Amount,
                        Description = b.Description,
                        EffectiveDate = b.EffectiveDate,
                        EndDate = b.EndDate,
                        Status = b.Status
                    })
                    .ToListAsync();

                return Ok(new
                    PagedResponseDto<BenefitResponseDto>
                {
                    Data = benefits,
                    PageNumber = pagination.PageNumber,
                    PageSize = pagination.PageSize,
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    HasNextPage = pagination.PageNumber
                        < totalPages,
                    HasPreviousPage =
                        pagination.PageNumber > 1
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to get benefits",
                    error = ex.Message
                });
            }
        }

        // POST: api/v1/benefit
        [HttpPost]
        [Authorize(Roles = "Admin,PayrollProcessor")]
        public async Task<IActionResult> Create(
            [FromBody] BenefitCreateDto dto)
        {
            try
            {
                var benefit = new Benefit
                {
                    EmployeeId = dto.EmployeeId,
                    BenefitType = dto.BenefitType,
                    Amount = dto.Amount,
                    Description = dto.Description,
                    EffectiveDate = dto.EffectiveDate,
                    EndDate = dto.EndDate,
                    Status = "Active",
                    CreatedAt = DateTime.Now
                };

                _context.Benefits.Add(benefit);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Benefit added successfully",
                    benefitId = benefit.BenefitId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to add benefit",
                    error = ex.Message
                });
            }
        }

        // PUT: api/v1/benefit/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,PayrollProcessor")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] BenefitUpdateDto dto)
        {
            try
            {
                var benefit = await _context.Benefits
                    .FindAsync(id);

                if (benefit == null)
                    return NotFound(new
                    {
                        message = "Benefit not found"
                    });

                if (dto.Amount != null)
                    benefit.Amount = dto.Amount.Value;
                if (dto.Description != null)
                    benefit.Description = dto.Description;
                if (dto.EndDate != null)
                    benefit.EndDate = dto.EndDate;
                if (dto.Status != null)
                    benefit.Status = dto.Status;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Benefit updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to update benefit",
                    error = ex.Message
                });
            }
        }
    }
}