using EasypayAPI.Data;
using EasypayAPI.DTOs;
using EasypayAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EasypayAPI.Services
{
    public class PayrollService
    {
        private readonly EasypayDbContext _context;

        public PayrollService(
            EasypayDbContext context)
        {
            _context = context;
        }

        // Get All Payrolls
        public async Task<List<PayrollResponseDto>>
            GetAllAsync()
        {
            return await _context.Payrolls
                .Include(p => p.Employee)
                .Select(p => new PayrollResponseDto
                {
                    PayrollId = p.PayrollId,
                    EmployeeId = p.EmployeeId,
                    EmployeeName = p.Employee!.FirstName
                        + " " + p.Employee.LastName,
                    Department = p.Employee.Department
                        ?? string.Empty,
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
        }

        // Get Payroll By Employee
        public async Task<List<PayrollResponseDto>>
            GetByEmployeeAsync(int employeeId)
        {
            return await _context.Payrolls
                .Include(p => p.Employee)
                .Where(p => p.EmployeeId == employeeId)
                .Select(p => new PayrollResponseDto
                {
                    PayrollId = p.PayrollId,
                    EmployeeId = p.EmployeeId,
                    EmployeeName = p.Employee!.FirstName
                        + " " + p.Employee.LastName,
                    Department = p.Employee.Department
                        ?? string.Empty,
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
        }

        // Process Payroll
        public async Task<(bool success,
            string message,
            decimal netSalary,
            int payrollId)>
            ProcessPayrollAsync(PayrollCreateDto dto)
        {
            // Check already processed
            var existing = await _context.Payrolls
                .FirstOrDefaultAsync(p =>
                    p.EmployeeId == dto.EmployeeId
                    && p.Month == dto.Month
                    && p.Year == dto.Year);

            if (existing != null)
                return (false,
                    "Payroll already processed",
                    0, 0);

            // Get Employee
            var employee = await _context.Employees
                .FindAsync(dto.EmployeeId);

            if (employee == null)
                return (false,
                    "Employee not found",
                    0, 0);

            // Get Policies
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

            // Calculate from Policies
            decimal hra = basicSalary *
                hraPercent / 100;
            decimal pf = basicSalary *
                pfPercent / 100;
            decimal tax = basicSalary *
                taxPercent / 100;
            decimal bonus = basicSalary *
                bonusPercent / 100;

            // Get Overtime from TimeSheets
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

            // Get Leave Days from LeaveRequests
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

            // Calculate Final
            decimal grossSalary = basicSalary +
                hra + overtimeAmount + bonus;
            decimal netSalary = grossSalary -
                pf - tax - leaveDeduction;

            // Create Payroll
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

            _context.Payrolls.Add(payroll);
            await _context.SaveChangesAsync();

            // Notify Employee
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
                        dto.Month + "/" + dto.Year +
                        " Net Salary: " +
                        netSalary.ToString("F2"),
                    Type = "Payroll",
                    IsRead = false,
                    CreatedAt = DateTime.Now
                });

            await _context.SaveChangesAsync();

            return (true,
                "Payroll processed successfully",
                netSalary,
                payroll.PayrollId);
        }

        // Update Payroll Status
        public async Task<(bool success,
            string message)>
            UpdateStatusAsync(
                int id,
                string status)
        {
            var payroll = await _context.Payrolls
                .FindAsync(id);

            if (payroll == null)
                return (false, "Payroll not found");

            payroll.Status = status;
            await _context.SaveChangesAsync();

            return (true,
                "Payroll status updated");
        }
    }
}