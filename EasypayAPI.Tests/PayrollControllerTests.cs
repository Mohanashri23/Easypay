using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EasypayAPI.Controllers;
using EasypayAPI.Data;
using EasypayAPI.DTOs;
using EasypayAPI.Models;
using EasypayAPI.Repositories;

namespace EasypayAPI.Tests
{
    public class PayrollControllerTests
    {
        private EasypayDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder
                <EasypayDbContext>()
                .UseInMemoryDatabase(
                    databaseName: Guid.NewGuid()
                    .ToString())
                .Options;
            return new EasypayDbContext(options);
        }

        private async Task<(EasypayDbContext, int)>
            SetupAsync()
        {
            var context = GetDbContext();

            var user = new User
            {
                Username = "sarah",
                Email = "sarah@easypay.com",
                PasswordHash = "hashedpwd",
                Role = "Employee",
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var employee = new Employee
            {
                UserId = user.UserId,
                FirstName = "Sarah",
                LastName = "Johnson",
                Gender = "Female",
                Department = "IT",
                Designation = "Developer",
                EmploymentType = "Full-time",
                DateOfJoining = DateTime.Now,
                BasicSalary = 50000,
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            context.Employees.Add(employee);

            context.PayrollPolicies.AddRange(
                new PayrollPolicy
                {
                    PolicyName = "HRA",
                    PolicyType = "HRA",
                    Percentage = 40,
                    IsActive = true
                },
                new PayrollPolicy
                {
                    PolicyName = "PF",
                    PolicyType = "PF",
                    Percentage = 12,
                    IsActive = true
                },
                new PayrollPolicy
                {
                    PolicyName = "Tax",
                    PolicyType = "Tax",
                    Percentage = 10,
                    IsActive = true
                },
                new PayrollPolicy
                {
                    PolicyName = "Bonus",
                    PolicyType = "Bonus",
                    Percentage = 5,
                    IsActive = true
                }
            );
            await context.SaveChangesAsync();

            return (context, employee.EmployeeId);
        }

        private async Task<(EasypayDbContext, int, int)>
            SetupWithPayrollAsync()
        {
            var (context, employeeId) =
                await SetupAsync();

            var payroll = new Payroll
            {
                EmployeeId = employeeId,
                Month = DateTime.Now.Month,
                Year = DateTime.Now.Year,
                BasicSalary = 50000,
                HRA = 20000,
                PFDeduction = 6000,
                TaxDeduction = 5000,
                Bonus = 2500,
                OvertimeHours = 0,
                OvertimeAmount = 0,
                LeaveDays = 0,
                LeaveDeduction = 0,
                GrossSalary = 72500,
                NetSalary = 61500,
                Status = "Pending",
                ProcessedDate = DateTime.Now
            };
            context.Payrolls.Add(payroll);
            await context.SaveChangesAsync();

            return (context, employeeId,
                payroll.PayrollId);
        }

        // TEST 1: Get All Payrolls
        [Fact]
        public async Task GetAll_ReturnsOk()
        {
            var (context, _) =
                await SetupAsync();
            var controller =
                new PayrollController(
                    context,
                    new PayrollRepository(context));
            var pagination = new PaginationDto
            {
                PageNumber = 1,
                PageSize = 10
            };

            var result = await controller
                .GetAll(pagination);

            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 2: Get Payroll By Employee
        [Fact]
        public async Task GetByEmployee_ValidId_ReturnsOk()
        {
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new PayrollController(
                    context,
                    new PayrollRepository(context));
            var pagination = new PaginationDto
            {
                PageNumber = 1,
                PageSize = 10
            };

            var result = await controller
                .GetByEmployee(
                    employeeId, pagination);

            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 3: Process Payroll
        [Fact]
        public async Task ProcessPayroll_ValidData_ReturnsOk()
        {
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new PayrollController(
                    context,
                    new PayrollRepository(context));

            var dto = new PayrollCreateDto
            {
                EmployeeId = employeeId,
                Month = DateTime.Now.Month,
                Year = DateTime.Now.Year,
                ProcessedBy = 1
            };

            var result = await controller
                .ProcessPayroll(dto);

            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 4: Process Duplicate Payroll
        [Fact]
        public async Task ProcessPayroll_Duplicate_ReturnsBadRequest()
        {
            var (context, employeeId, _) =
                await SetupWithPayrollAsync();
            var controller =
                new PayrollController(
                    context,
                    new PayrollRepository(context));

            var dto = new PayrollCreateDto
            {
                EmployeeId = employeeId,
                Month = DateTime.Now.Month,
                Year = DateTime.Now.Year,
                ProcessedBy = 1
            };

            var result = await controller
                .ProcessPayroll(dto);

            Assert.IsType
                <BadRequestObjectResult>(result);
        }

        // TEST 5: Process Invalid Employee
        [Fact]
        public async Task ProcessPayroll_InvalidEmployee_ReturnsNotFound()
        {
            var context = GetDbContext();
            var controller =
                new PayrollController(
                    context,
                    new PayrollRepository(context));

            var dto = new PayrollCreateDto
            {
                EmployeeId = 999,
                Month = DateTime.Now.Month,
                Year = DateTime.Now.Year,
                ProcessedBy = 1
            };

            var result = await controller
                .ProcessPayroll(dto);

            Assert.IsType
                <NotFoundObjectResult>(result);
        }

        // TEST 6: Update Status to Verified
        [Fact]
        public async Task UpdateStatus_ToVerified_ReturnsOk()
        {
            var (context, _, payrollId) =
                await SetupWithPayrollAsync();
            var controller =
                new PayrollController(
                    context,
                    new PayrollRepository(context));

            var dto = new PayrollUpdateStatusDto
            {
                Status = "Verified"
            };

            var result = await controller
                .UpdateStatus(payrollId, dto);

            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 7: Update Status to Paid
        [Fact]
        public async Task UpdateStatus_ToPaid_ReturnsOk()
        {
            var (context, _, payrollId) =
                await SetupWithPayrollAsync();
            var controller =
                new PayrollController(
                    context,
                    new PayrollRepository(context));

            var dto = new PayrollUpdateStatusDto
            {
                Status = "Paid"
            };

            var result = await controller
                .UpdateStatus(payrollId, dto);

            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 8: Update Invalid Payroll
        [Fact]
        public async Task UpdateStatus_InvalidId_ReturnsNotFound()
        {
            var context = GetDbContext();
            var controller =
                new PayrollController(
                    context,
                    new PayrollRepository(context));

            var dto = new PayrollUpdateStatusDto
            {
                Status = "Verified"
            };

            var result = await controller
                .UpdateStatus(999, dto);

            Assert.IsType
                <NotFoundObjectResult>(result);
        }

        // TEST 9: Verify Calculation
        [Fact]
        public async Task ProcessPayroll_VerifyCalculation()
        {
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new PayrollController(
                    context,
                    new PayrollRepository(context));

            var dto = new PayrollCreateDto
            {
                EmployeeId = employeeId,
                Month = DateTime.Now.Month,
                Year = DateTime.Now.Year,
                ProcessedBy = 1
            };

            await controller.ProcessPayroll(dto);

            var payroll = await context.Payrolls
                .FirstOrDefaultAsync(p =>
                    p.EmployeeId == employeeId
                    && p.Month == DateTime.Now.Month
                    && p.Year == DateTime.Now.Year);

            Assert.NotNull(payroll);
            Assert.Equal(50000,
                payroll.BasicSalary);
            Assert.Equal(20000, payroll.HRA);
            Assert.Equal(6000,
                payroll.PFDeduction);
            Assert.Equal(5000,
                payroll.TaxDeduction);
            Assert.Equal(2500, payroll.Bonus);
            Assert.Equal("Pending",
                payroll.Status);
        }
    }
}