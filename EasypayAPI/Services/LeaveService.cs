using EasypayAPI.Data;
using EasypayAPI.DTOs;
using EasypayAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EasypayAPI.Services
{
    public class LeaveService
    {
        private readonly EasypayDbContext _context;

        public LeaveService(
            EasypayDbContext context)
        {
            _context = context;
        }

        // Get All Leaves
        public async Task<List<LeaveResponseDto>>
            GetAllAsync()
        {
            return await _context.LeaveRequests
                .Include(l => l.Employee)
                .Select(l => new LeaveResponseDto
                {
                    LeaveId = l.LeaveId,
                    EmployeeId = l.EmployeeId,
                    EmployeeName = l.Employee!.FirstName
                        + " " + l.Employee.LastName,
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
        }

        // Get Leaves By Employee
        public async Task<List<LeaveResponseDto>>
            GetByEmployeeAsync(int employeeId)
        {
            return await _context.LeaveRequests
                .Include(l => l.Employee)
                .Where(l => l.EmployeeId == employeeId)
                .Select(l => new LeaveResponseDto
                {
                    LeaveId = l.LeaveId,
                    EmployeeId = l.EmployeeId,
                    EmployeeName = l.Employee!.FirstName
                        + " " + l.Employee.LastName,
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
        }

        // Create Leave Request
        public async Task<(bool success,
            string message,
            int leaveId,
            int totalDays)>
            CreateAsync(LeaveCreateDto dto)
        {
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

            // Notify Manager
            var employee = await _context.Employees
                .Include(e => e.Manager)
                .FirstOrDefaultAsync(e =>
                    e.EmployeeId == dto.EmployeeId);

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

                await _context.SaveChangesAsync();
            }

            return (true,
                "Leave submitted successfully",
                leave.LeaveId,
                totalDays);
        }

        // Approve/Reject Leave
        public async Task<(bool success,
            string message)>
            UpdateStatusAsync(
                int id,
                LeaveUpdateDto dto)
        {
            var leave = await _context.LeaveRequests
                .Include(l => l.Employee)
                .FirstOrDefaultAsync(l =>
                    l.LeaveId == id);

            if (leave == null)
                return (false, "Leave not found");

            leave.Status = dto.Status;
            leave.ApprovedBy = dto.ApprovedBy;
            leave.ApprovedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            // Notify Employee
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

            return (true,
                "Leave " + dto.Status +
                " successfully");
        }
    }
}