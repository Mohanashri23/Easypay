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
    public class TimesheetController : ControllerBase
    {
        private readonly EasypayDbContext _context;

        public TimesheetController(
            EasypayDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/timesheet
        [HttpGet]
        [Authorize(Roles = "Admin,PayrollProcessor,Manager")]
        public async Task<IActionResult> GetAll(
            [FromQuery] PaginationDto pagination,
            [FromQuery] string? search = null,
            [FromQuery] string? status = null,
            [FromQuery] DateTime? workDate = null,
            [FromQuery] int? managerId = null)
        {
            try
            {
                var query = _context.TimeSheets
                    .Include(t => t.Employee)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(search))
                    query = query.Where(t =>
                        t.Employee!.FirstName
                            .Contains(search) ||
                        t.Employee.LastName
                            .Contains(search));

                if (!string.IsNullOrEmpty(status))
                    query = query.Where(t =>
                        t.Status == status);

                if (workDate.HasValue)
                    query = query.Where(t =>
                        t.WorkDate == workDate.Value);

                if (managerId.HasValue)
                    query = query.Where(t =>
                        t.Employee!.ManagerId == managerId.Value);

                var totalRecords = await query
                    .CountAsync();
                var totalPages = (int)Math.Ceiling(
                    totalRecords /
                    (double)pagination.PageSize);

                var timesheets = await query
                    .Skip((pagination.PageNumber - 1)
                        * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .Select(t => new TimesheetResponseDto
                    {
                        TimesheetId = t.TimesheetId,
                        EmployeeId = t.EmployeeId,
                        EmployeeName = t.Employee!
                            .FirstName + " " +
                            t.Employee.LastName,
                        WorkDate = t.WorkDate,
                        HoursWorked = t.HoursWorked,
                        NormalHours = t.NormalHours,
                        OvertimeHours = t.OvertimeHours,
                        Description = t.Description,
                        Status = t.Status,
                        SubmittedAt = t.SubmittedAt
                    })
                    .ToListAsync();

                return Ok(new
                    PagedResponseDto<TimesheetResponseDto>
                {
                    Data = timesheets,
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
                    message = "Failed to get timesheets",
                    error = ex.Message
                });
            }
        }

        // GET: api/v1/timesheet/employee/{id}
        [HttpGet("employee/{id}")]
        public async Task<IActionResult> GetByEmployee(
            int id,
            [FromQuery] PaginationDto pagination)
        {
            try
            {
                var query = _context.TimeSheets
                    .Include(t => t.Employee)
                    .Where(t => t.EmployeeId == id);

                var totalRecords = await query
                    .CountAsync();
                var totalPages = (int)Math.Ceiling(
                    totalRecords /
                    (double)pagination.PageSize);

                var timesheets = await query
                    .Skip((pagination.PageNumber - 1)
                        * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .Select(t => new TimesheetResponseDto
                    {
                        TimesheetId = t.TimesheetId,
                        EmployeeId = t.EmployeeId,
                        EmployeeName = t.Employee!
                            .FirstName + " " +
                            t.Employee.LastName,
                        WorkDate = t.WorkDate,
                        HoursWorked = t.HoursWorked,
                        NormalHours = t.NormalHours,
                        OvertimeHours = t.OvertimeHours,
                        Description = t.Description,
                        Status = t.Status,
                        SubmittedAt = t.SubmittedAt
                    })
                    .ToListAsync();

                return Ok(new
                    PagedResponseDto<TimesheetResponseDto>
                {
                    Data = timesheets,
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
                    message = "Failed to get timesheets",
                    error = ex.Message
                });
            }
        }

        // POST: api/v1/timesheet
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] TimesheetCreateDto dto)
        {
            try
            {
                var existing = await _context.TimeSheets
                    .FirstOrDefaultAsync(t =>
                        t.EmployeeId == dto.EmployeeId
                        && t.WorkDate == dto.WorkDate);

                if (existing != null)
                    return BadRequest(new
                    {
                        message = "Timesheet already " +
                            "exists for this date"
                    });

                decimal normalHours = 8;
                decimal overtimeHours =
                    dto.HoursWorked > 8
                    ? dto.HoursWorked - 8 : 0;

                var timesheet = new TimeSheet
                {
                    EmployeeId = dto.EmployeeId,
                    WorkDate = dto.WorkDate,
                    HoursWorked = dto.HoursWorked,
                    NormalHours = normalHours,
                    OvertimeHours = overtimeHours,
                    Description = dto.Description,
                    Status = "Submitted",
                    SubmittedAt = DateTime.Now
                };

                _context.TimeSheets.Add(timesheet);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Timesheet submitted",
                    timesheetId = timesheet.TimesheetId,
                    overtimeHours = overtimeHours
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to submit timesheet",
                    error = ex.Message
                });
            }
        }

        // PUT: api/v1/timesheet/{id}/status
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] TimesheetUpdateDto dto)
        {
            try
            {
                var timesheet = await _context.TimeSheets
                    .FindAsync(id);

                if (timesheet == null)
                    return NotFound(new
                    {
                        message = "Timesheet not found"
                    });

                timesheet.Status = dto.Status;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Timesheet status updated"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to update timesheet",
                    error = ex.Message
                });
            }
        }
    }
}