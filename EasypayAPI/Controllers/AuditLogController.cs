using Asp.Versioning;
using EasypayAPI.Data;
using EasypayAPI.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EasypayAPI.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AuditLogController : ControllerBase
    {
        private readonly EasypayDbContext _context;

        public AuditLogController(
            EasypayDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/AuditLog
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] PaginationDto pagination,
            [FromQuery] string? action = null,
            [FromQuery] string? tableAffected = null)
        {
            try
            {
                var query = _context.AuditLogs
                    .AsQueryable();

                if (!string.IsNullOrEmpty(action))
                    query = query.Where(a =>
                        a.Action.Contains(action));

                if (!string.IsNullOrEmpty(tableAffected))
                    query = query.Where(a =>
                        a.TableAffected == tableAffected);

                query = query.OrderByDescending(
                    a => a.Timestamp);

                var totalRecords = await query
                    .CountAsync();
                var totalPages = (int)Math.Ceiling(
                    totalRecords /
                    (double)pagination.PageSize);

                var logs = await query
                    .Skip((pagination.PageNumber - 1)
                        * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .ToListAsync();

                return Ok(new
                {
                    data = logs,
                    pageNumber = pagination.PageNumber,
                    pageSize = pagination.PageSize,
                    totalPages = totalPages,
                    totalRecords = totalRecords
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to get audit logs",
                    error = ex.Message
                });
            }
        }
    }
}
