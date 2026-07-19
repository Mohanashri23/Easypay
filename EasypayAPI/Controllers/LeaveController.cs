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
    public class LeaveController : ControllerBase
    {
        private readonly EasypayDbContext _context;

        public LeaveController(
            EasypayDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/leave
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetAll(
            [FromQuery] PaginationDto pagination,
            [FromQuery] string? search = null,
            [FromQuery] string? status = null,
            [FromQuery] string? leaveType = null,
            [FromQuery] int? managerId = null)
        {
            try
            {
                var query = _context.LeaveRequests
                    .Include(l => l.Employee)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(search))
                    query = query.Where(l =>
                        l.Employee!.FirstName
                            .Contains(search) ||
                        l.Employee.LastName
                            .Contains(search));

                if (!string.IsNullOrEmpty(status))
                    query = query.Where(l =>
                        l.Status == status);

                if (!string.IsNullOrEmpty(leaveType))
                    query = query.Where(l =>
                        l.LeaveType == leaveType);

                if (managerId.HasValue)
                    query = query.Where(l =>
                        l.Employee!.ManagerId == managerId.Value);

                var totalRecords = await query
                    .CountAsync();
                var totalPages = (int)Math.Ceiling(
                    totalRecords /
                    (double)pagination.PageSize);

                var leaves = await query
                    .Skip((pagination.PageNumber - 1)
                        * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .Select(l => new LeaveResponseDto
                    {
                        LeaveId = l.LeaveId,
                        EmployeeId = l.EmployeeId,
                        EmployeeName = l.Employee!
                            .FirstName + " " +
                            l.Employee.LastName,
                        LeaveType = l.LeaveType,
                        StartDate = l.StartDate,
                        EndDate = l.EndDate,
                        TotalDays = l.TotalDays,
                        Reason = l.Reason,
                        Status = l.Status,
                        ApprovedBy = l.ApprovedBy,
                        ApprovedAt = l.ApprovedAt,
                        CreatedAt = l.CreatedAt
                    })
                    .ToListAsync();

                return Ok(new
                    PagedResponseDto<LeaveResponseDto>
                {
                    Data = leaves,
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
                    message = "Failed to get leaves",
                    error = ex.Message
                });
            }
        }

        // GET: api/v1/leave/employee/{id}
        [HttpGet("employee/{id}")]
        public async Task<IActionResult> GetByEmployee(
            int id,
            [FromQuery] PaginationDto pagination)
        {
            try
            {
                var query = _context.LeaveRequests
                    .Include(l => l.Employee)
                    .Where(l => l.EmployeeId == id);

                var totalRecords = await query
                    .CountAsync();
                var totalPages = (int)Math.Ceiling(
                    totalRecords /
                    (double)pagination.PageSize);

                var leaves = await query
                    .Skip((pagination.PageNumber - 1)
                        * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .Select(l => new LeaveResponseDto
                    {
                        LeaveId = l.LeaveId,
                        EmployeeId = l.EmployeeId,
                        EmployeeName = l.Employee!
                            .FirstName + " " +
                            l.Employee.LastName,
                        LeaveType = l.LeaveType,
                        StartDate = l.StartDate,
                        EndDate = l.EndDate,
                        TotalDays = l.TotalDays,
                        Reason = l.Reason,
                        Status = l.Status,
                        ApprovedBy = l.ApprovedBy,
                        ApprovedAt = l.ApprovedAt,
                        CreatedAt = l.CreatedAt
                    })
                    .ToListAsync();

                return Ok(new
                    PagedResponseDto<LeaveResponseDto>
                {
                    Data = leaves,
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
                    message = "Failed to get leaves",
                    error = ex.Message
                });
            }
        }

        // POST: api/v1/leave
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] LeaveCreateDto dto)
        {
            try
            {
                if (dto.EndDate < dto.StartDate)
                    return BadRequest(new
                    {
                        message = "End date cannot be before start date"
                    });

                int totalDays = (int)(dto.EndDate -
                    dto.StartDate).TotalDays + 1;

                var leave = new LeaveRequest
                {
                    EmployeeId = dto.EmployeeId,
                    LeaveType = dto.LeaveType,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    TotalDays = totalDays,
                    Reason = dto.Reason,
                    Status = "Pending",
                    CreatedAt = DateTime.Now
                };

                _context.LeaveRequests.Add(leave);
                await _context.SaveChangesAsync();

                var employee = await _context.Employees
                    .Include(e => e.Manager)
                    .FirstOrDefaultAsync(e =>
                        e.EmployeeId == dto.EmployeeId);

                // Notify Manager if exists
                if (employee?.ManagerId != null)
                {
                    var managerUserId = await _context
                        .Employees
                        .Where(e => e.EmployeeId ==
                            employee.ManagerId)
                        .Select(e => e.UserId)
                        .FirstOrDefaultAsync();

                    _context.Notifications.Add(
                        new Notification
                        {
                            UserId = managerUserId,
                            Title = "New Leave Request",
                            Message = employee.FirstName +
                                " " + employee.LastName +
                                " requested " +
                                dto.LeaveType +
                                " leave for " +
                                totalDays + " days",
                            Type = "Leave",
                            IsRead = false,
                            CreatedAt = DateTime.Now
                        });
                }

                // ALWAYS notify Admin (UserId = 1)
                _context.Notifications.Add(
                    new Notification
                    {
                        UserId = 1,
                        Title = "New Leave Request",
                        Message = (employee?.FirstName ?? "Employee") +
                            " " + (employee?.LastName ?? "") +
                            " requested " +
                            dto.LeaveType +
                            " leave for " +
                            totalDays + " days",
                        Type = "Leave",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    });

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Leave request submitted",
                    leaveId = leave.LeaveId,
                    totalDays = totalDays
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to submit leave",
                    error = ex.Message
                });
            }
        }

        // PUT: api/v1/leave/{id}/approve
        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> ApproveLeave(
            int id,
            [FromBody] LeaveUpdateDto dto)
        {
            try
            {
                var leave = await _context.LeaveRequests
                    .Include(l => l.Employee)
                    .FirstOrDefaultAsync(l =>
                        l.LeaveId == id);

                if (leave == null)
                    return NotFound(new
                    {
                        message = "Leave not found"
                    });

                leave.Status = dto.Status;
                leave.ApprovedBy = dto.ApprovedBy;
                leave.ApprovedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                var employeeUserId = await _context
                    .Employees
                    .Where(e => e.EmployeeId ==
                        leave.EmployeeId)
                    .Select(e => e.UserId)
                    .FirstOrDefaultAsync();

                _context.Notifications.Add(
                    new Notification
                    {
                        UserId = employeeUserId,
                        Title = "Leave " + dto.Status,
                        Message = "Your " +
                            leave.LeaveType +
                            " leave has been " +
                            dto.Status,
                        Type = "Leave",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    });

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Leave " + dto.Status
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to update leave",
                    error = ex.Message
                });
            }
        }
    }
}