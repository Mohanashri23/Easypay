using System.Security.Claims;
using Asp.Versioning;
using EasypayAPI.Data;
using EasypayAPI.Repositories;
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
    public class PayrollController : ControllerBase
    {
        private readonly EasypayDbContext _context;
        private readonly IPayrollRepository _payrollRepo;

        public PayrollController(
            EasypayDbContext context,
            IPayrollRepository payrollRepo)
        {
            _context = context;
            _payrollRepo = payrollRepo;
        }

        // GET: api/v1/payroll
        [HttpGet]
        [Authorize(Roles = "Admin,PayrollProcessor,Manager")]
        public async Task<IActionResult> GetAll(
            [FromQuery] PaginationDto pagination,
            [FromQuery] string? search = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] string? status = null,
            [FromQuery] int? managerId = null)
        {
            try
            {
                var query = _context.Payrolls
                    .Include(p => p.Employee)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(search))
                    query = query.Where(p =>
                        p.Employee!.FirstName
                            .Contains(search) ||
                        p.Employee.LastName
                            .Contains(search));

                if (month.HasValue)
                    query = query.Where(p =>
                        p.Month == month.Value);

                if (year.HasValue)
                    query = query.Where(p =>
                        p.Year == year.Value);

                if (!string.IsNullOrEmpty(status))
                    query = query.Where(p =>
                        p.Status == status);

                if (managerId.HasValue)
                    query = query.Where(p =>
                        p.Employee!.ManagerId == managerId.Value);

                var totalRecords = await query
                    .CountAsync();
                var totalPages = (int)Math.Ceiling(
                    totalRecords /
                    (double)pagination.PageSize);

                var payrolls = await query
                    .Skip((pagination.PageNumber - 1)
                        * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .Select(p => new PayrollResponseDto
                    {
                        PayrollId = p.PayrollId,
                        EmployeeId = p.EmployeeId,
                        EmployeeName = p.Employee!
                            .FirstName + " " +
                            p.Employee.LastName,
                        Department = p.Employee
                            .Department ?? string.Empty,
                        Month = p.Month,
                        Year = p.Year,
                        BasicSalary = p.BasicSalary,
                        HRA = p.HRA,
                        PFDeduction = p.PFDeduction,
                        TaxDeduction = p.TaxDeduction,
                        Bonus = p.Bonus,
                        OvertimeHours = p.OvertimeHours,
                        OvertimeAmount = p.OvertimeAmount,
                        LeaveDays = p.LeaveDays,
                        LeaveDeduction = p.LeaveDeduction,
                        GrossSalary = p.GrossSalary,
                        NetSalary = p.NetSalary,
                        Status = p.Status,
                        ProcessedDate = p.ProcessedDate
                    })
                    .ToListAsync();

                return Ok(new
                    PagedResponseDto<PayrollResponseDto>
                {
                    Data = payrolls,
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
                    message = "Failed to get payrolls",
                    error = ex.Message
                });
            }
        }

        // GET: api/v1/payroll/employee/{id}
        [HttpGet("employee/{id}")]
        public async Task<IActionResult> GetByEmployee(
            int id,
            [FromQuery] PaginationDto pagination)
        {
            try
            {
                var query = _context.Payrolls
                    .Include(p => p.Employee)
                    .Where(p => p.EmployeeId == id);

                var totalRecords = await query
                    .CountAsync();
                var totalPages = (int)Math.Ceiling(
                    totalRecords /
                    (double)pagination.PageSize);

                var payrolls = await query
                    .Skip((pagination.PageNumber - 1)
                        * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .Select(p => new PayrollResponseDto
                    {
                        PayrollId = p.PayrollId,
                        EmployeeId = p.EmployeeId,
                        EmployeeName = p.Employee!
                            .FirstName + " " +
                            p.Employee.LastName,
                        Department = p.Employee
                            .Department ?? string.Empty,
                        Month = p.Month,
                        Year = p.Year,
                        BasicSalary = p.BasicSalary,
                        HRA = p.HRA,
                        PFDeduction = p.PFDeduction,
                        TaxDeduction = p.TaxDeduction,
                        Bonus = p.Bonus,
                        OvertimeHours = p.OvertimeHours,
                        OvertimeAmount = p.OvertimeAmount,
                        LeaveDays = p.LeaveDays,
                        LeaveDeduction = p.LeaveDeduction,
                        GrossSalary = p.GrossSalary,
                        NetSalary = p.NetSalary,
                        Status = p.Status,
                        ProcessedDate = p.ProcessedDate
                    })
                    .ToListAsync();

                return Ok(new
                    PagedResponseDto<PayrollResponseDto>
                {
                    Data = payrolls,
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
                    message = "Failed to get payrolls",
                    error = ex.Message
                });
            }
        }

        // POST: api/v1/payroll/process
        [HttpPost("process")]
        [Authorize(Roles = "Admin,PayrollProcessor")]
        public async Task<IActionResult> ProcessPayroll(
            [FromBody] PayrollCreateDto dto)
        {
            try
            {
                var now = DateTime.Now;
                if (dto.Month != now.Month ||
                    dto.Year != now.Year)
                    return BadRequest(new
                    {
                        message = "Payroll can only be " +
                            "processed for the current month"
                    });

                // Self-processing block (maker-checker
                // control): a user cannot process their
                // own payroll
                var userIdClaim = User?.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (int.TryParse(userIdClaim,
                    out var currentUserId))
                {
                    var currentEmployeeId = await _context
                        .Employees
                        .Where(e =>
                            e.UserId == currentUserId)
                        .Select(e => (int?)e.EmployeeId)
                        .FirstOrDefaultAsync();

                    if (currentEmployeeId ==
                        dto.EmployeeId)
                        return BadRequest(new
                        {
                            message = "You cannot process " +
                                "your own payroll"
                        });
                }

                var existing = await _payrollRepo
                    .GetByEmployeeMonthYearAsync(
                        dto.EmployeeId,
                        dto.Month,
                        dto.Year);

                if (existing != null)
                    return BadRequest(new
                    {
                        message = "Payroll already " +
                            "processed for this month"
                    });

                var employee = await _context.Employees
                    .FindAsync(dto.EmployeeId);

                if (employee == null)
                    return NotFound(new
                    {
                        message = "Employee not found"
                    });

                var policies = await _context
                    .PayrollPolicies
                    .Where(p => p.IsActive == true)
                    .ToListAsync();

                decimal hraPercent = policies
                    .FirstOrDefault(p =>
                        p.PolicyType == "HRA")
                    ?.Percentage ?? 40;

                decimal pfPercent = policies
                    .FirstOrDefault(p =>
                        p.PolicyType == "PF")
                    ?.Percentage ?? 12;

                decimal taxPercent = policies
                    .FirstOrDefault(p =>
                        p.PolicyType == "Tax")
                    ?.Percentage ?? 10;

                decimal bonusPercent = policies
                    .FirstOrDefault(p =>
                        p.PolicyType == "Bonus")
                    ?.Percentage ?? 5;

                decimal basicSalary =
                    employee.BasicSalary ?? 0;

                decimal hra = basicSalary *
                    hraPercent / 100;
                decimal pf = basicSalary *
                    pfPercent / 100;
                decimal tax = basicSalary *
                    taxPercent / 100;
                decimal bonus = basicSalary *
                    bonusPercent / 100;

                var overtimeHours = await _context
                    .TimeSheets
                    .Where(t =>
                        t.EmployeeId == dto.EmployeeId
                        && t.WorkDate.Month == dto.Month
                        && t.WorkDate.Year == dto.Year
                        && t.Status == "Approved")
                    .SumAsync(t => t.OvertimeHours);

                decimal hourlyRate = basicSalary /
                    (26 * 8);
                decimal overtimeAmount = overtimeHours *
                    hourlyRate * 1.5m;

                var leaveDays = await _context
                    .LeaveRequests
                    .Where(l =>
                        l.EmployeeId == dto.EmployeeId
                        && l.StartDate.Month == dto.Month
                        && l.StartDate.Year == dto.Year
                        && l.Status == "Approved")
                    .SumAsync(l => l.TotalDays);

                decimal dailyRate = basicSalary / 26;
                decimal leaveDeduction = leaveDays *
                    dailyRate;

                decimal grossSalary = basicSalary +
                    hra + overtimeAmount + bonus;
                decimal netSalary = grossSalary -
                    pf - tax - leaveDeduction;

                var payroll = new Payroll
                {
                    EmployeeId = dto.EmployeeId,
                    Month = dto.Month,
                    Year = dto.Year,
                    BasicSalary = basicSalary,
                    HRA = hra,
                    PFDeduction = pf,
                    TaxDeduction = tax,
                    Bonus = bonus,
                    OvertimeHours = overtimeHours,
                    OvertimeAmount = overtimeAmount,
                    LeaveDays = leaveDays,
                    LeaveDeduction = leaveDeduction,
                    GrossSalary = grossSalary,
                    NetSalary = netSalary,
                    Status = "Pending",
                    ProcessedBy = dto.ProcessedBy,
                    ProcessedDate = DateTime.Now
                };

                await _payrollRepo.AddAsync(payroll);
                await _payrollRepo.SaveAsync();

                var userId = await _context.Employees
                    .Where(e =>
                        e.EmployeeId == dto.EmployeeId)
                    .Select(e => e.UserId)
                    .FirstOrDefaultAsync();

                _context.Notifications.Add(
                    new Notification
                    {
                        UserId = userId,
                        Title = "Payroll Processed",
                        Message = "Your salary for " +
                            dto.Month + "/" +
                            dto.Year +
                            " Net Salary: " +
                            netSalary.ToString("F2"),
                        Type = "Payroll",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    });

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message =
                        "Payroll processed successfully",
                    netSalary = netSalary,
                    payrollId = payroll.PayrollId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to process payroll",
                    error = ex.Message
                });
            }
        }

        // PUT: api/v1/payroll/{id}/status
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin,PayrollProcessor")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] PayrollUpdateStatusDto dto)
        {
            try
            {
                var payroll = await _payrollRepo
                    .GetByIdAsync(id);

                if (payroll == null)
                    return NotFound(new
                    {
                        message = "Payroll not found"
                    });

                payroll.Status = dto.Status;

                // Payment simulation - salary credited
                if (dto.Status == "Paid")
                {
                    var txnId = "TXN" + DateTime.Now
                        .ToString("yyyyMMddHHmmss") +
                        payroll.PayrollId;

                    var employee = await _context.Employees
                        .FirstOrDefaultAsync(e =>
                            e.EmployeeId ==
                            payroll.EmployeeId);

                    // Notify the employee
                    _context.Notifications.Add(
                        new Notification
                        {
                            UserId = employee?.UserId ?? 0,
                            Title = "Salary Credited",
                            Message = "Salary of Rs." +
                                payroll.NetSalary
                                    .ToString("F2") +
                                " for " + payroll.Month +
                                "/" + payroll.Year +
                                " has been credited to " +
                                "your bank account. Ref: " +
                                txnId,
                            Type = "Payment",
                            IsRead = false,
                            CreatedAt = DateTime.Now
                        });

                    // Notify all admins (oversight)
                    var adminUserIds = await _context.Users
                        .Where(u => u.Role == "Admin")
                        .Select(u => u.UserId)
                        .ToListAsync();

                    foreach (var adminId in adminUserIds)
                    {
                        if (adminId == employee?.UserId)
                            continue;

                        _context.Notifications.Add(
                            new Notification
                            {
                                UserId = adminId,
                                Title = "Salary Disbursed",
                                Message = "Salary of Rs." +
                                    payroll.NetSalary
                                        .ToString("F2") +
                                    " credited to " +
                                    employee?.FirstName +
                                    " " +
                                    employee?.LastName +
                                    " for " +
                                    payroll.Month + "/" +
                                    payroll.Year +
                                    ". Ref: " + txnId,
                                Type = "Payment",
                                IsRead = false,
                                CreatedAt = DateTime.Now
                            });
                    }
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Payroll status updated"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to update status",
                    error = ex.Message
                });
            }
        }
    }
}