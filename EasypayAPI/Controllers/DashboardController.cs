using Asp.Versioning;
using EasypayAPI.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EasypayAPI.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly EasypayDbContext _context;

        public DashboardController(
            EasypayDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/dashboard
        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            try
            {
                var totalEmployees = await _context
                    .Employees
                    .Where(e => e.IsActive == true)
                    .CountAsync();

                var pendingPayrolls = await _context
                    .Payrolls
                    .Where(p => p.Status == "Pending")
                    .CountAsync();

                var pendingLeaves = await _context
                    .LeaveRequests
                    .Where(l => l.Status == "Pending")
                    .CountAsync();

                var paidPayrolls = await _context
                    .Payrolls
                    .Where(p => p.Status == "Paid")
                    .CountAsync();

                var recentPayrolls = await _context
                    .Payrolls
                    .Include(p => p.Employee)
                    .OrderByDescending(p =>
                        p.ProcessedDate)
                    .Take(5)
                    .Select(p => new
                    {
                        p.PayrollId,
                        EmployeeName = p.Employee!
                            .FirstName + " " +
                            p.Employee.LastName,
                        p.Month,
                        p.Year,
                        p.NetSalary,
                        p.Status
                    })
                    .ToListAsync();

                var recentLeaves = await _context
                    .LeaveRequests
                    .Include(l => l.Employee)
                    .OrderByDescending(l => l.CreatedAt)
                    .Take(5)
                    .Select(l => new
                    {
                        l.LeaveId,
                        EmployeeName = l.Employee!
                            .FirstName + " " +
                            l.Employee.LastName,
                        l.LeaveType,
                        l.TotalDays,
                        l.Status
                    })
                    .ToListAsync();

                return Ok(new
                {
                    totalEmployees,
                    pendingPayrolls,
                    pendingLeaves,
                    paidPayrolls,
                    recentPayrolls,
                    recentLeaves
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to get dashboard",
                    error = ex.Message
                });
            }
        }
    }
}