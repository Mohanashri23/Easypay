using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EasypayAPI.Controllers;
using EasypayAPI.Data;
using EasypayAPI.DTOs;
using EasypayAPI.Models;

namespace EasypayAPI.Tests
{
    public class TimesheetControllerTests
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
            await context.SaveChangesAsync();

            return (context, employee.EmployeeId);
        }

        private async Task<(EasypayDbContext, int, int)>
            SetupWithTimesheetAsync()
        {
            var (context, employeeId) =
                await SetupAsync();

            var timesheet = new TimeSheet
            {
                EmployeeId = employeeId,
                WorkDate = DateTime.Now.Date,
                HoursWorked = 10,
                NormalHours = 8,
                OvertimeHours = 2,
                Description = "Project work",
                Status = "Submitted",
                SubmittedAt = DateTime.Now
            };
            context.TimeSheets.Add(timesheet);
            await context.SaveChangesAsync();

            return (context, employeeId,
                timesheet.TimesheetId);
        }

        // TEST 1: Get All Timesheets
        [Fact]
        public async Task GetAll_ReturnsOk()
        {
            var (context, _) =
                await SetupAsync();
            var controller =
                new TimesheetController(context);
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

        // TEST 2: Get By Employee
        [Fact]
        public async Task GetByEmployee_ValidId_ReturnsOk()
        {
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new TimesheetController(context);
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

        // TEST 3: Create Timesheet
        [Fact]
        public async Task Create_ValidData_ReturnsOk()
        {
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new TimesheetController(context);

            var dto = new TimesheetCreateDto
            {
                EmployeeId = employeeId,
                WorkDate = DateTime.Now.Date,
                HoursWorked = 9,
                Description = "Development work"
            };

            var result = await controller
                .Create(dto);

            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 4: Create Duplicate Timesheet
        [Fact]
        public async Task Create_DuplicateDate_ReturnsBadRequest()
        {
            var (context, employeeId, _) =
                await SetupWithTimesheetAsync();
            var controller =
                new TimesheetController(context);

            var dto = new TimesheetCreateDto
            {
                EmployeeId = employeeId,
                WorkDate = DateTime.Now.Date,
                HoursWorked = 8,
                Description = "Duplicate"
            };

            var result = await controller
                .Create(dto);

            Assert.IsType
                <BadRequestObjectResult>(result);
        }

        // TEST 5: Overtime Calculation
        [Fact]
        public async Task Create_OvertimeCalculated()
        {
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new TimesheetController(context);

            var dto = new TimesheetCreateDto
            {
                EmployeeId = employeeId,
                WorkDate = DateTime.Now.Date,
                HoursWorked = 10,
                Description = "Overtime work"
            };

            await controller.Create(dto);

            var timesheet = await context
                .TimeSheets
                .FirstOrDefaultAsync(t =>
                    t.EmployeeId == employeeId);

            Assert.NotNull(timesheet);
            Assert.Equal(8,
                timesheet.NormalHours);
            Assert.Equal(2,
                timesheet.OvertimeHours);
        }

        // TEST 6: No Overtime
        [Fact]
        public async Task Create_NoOvertime_WhenExact8Hours()
        {
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new TimesheetController(context);

            var dto = new TimesheetCreateDto
            {
                EmployeeId = employeeId,
                WorkDate = DateTime.Now.Date,
                HoursWorked = 8,
                Description = "Normal work"
            };

            await controller.Create(dto);

            var timesheet = await context
                .TimeSheets
                .FirstOrDefaultAsync(t =>
                    t.EmployeeId == employeeId);

            Assert.NotNull(timesheet);
            Assert.Equal(0,
                timesheet.OvertimeHours);
        }

        // TEST 7: Status Default Submitted
        [Fact]
        public async Task Create_StatusDefaultSubmitted()
        {
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new TimesheetController(context);

            var dto = new TimesheetCreateDto
            {
                EmployeeId = employeeId,
                WorkDate = DateTime.Now.Date,
                HoursWorked = 8,
                Description = "Work"
            };

            await controller.Create(dto);

            var timesheet = await context
                .TimeSheets
                .FirstOrDefaultAsync(t =>
                    t.EmployeeId == employeeId);

            Assert.NotNull(timesheet);
            Assert.Equal("Submitted",
                timesheet.Status);
        }

        // TEST 8: Update Status Approved
        [Fact]
        public async Task UpdateStatus_ToApproved_ReturnsOk()
        {
            var (context, _, timesheetId) =
                await SetupWithTimesheetAsync();
            var controller =
                new TimesheetController(context);

            var dto = new TimesheetUpdateDto
            {
                Status = "Approved"
            };

            var result = await controller
                .UpdateStatus(timesheetId, dto);

            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 9: Update Invalid Timesheet
        [Fact]
        public async Task UpdateStatus_InvalidId_ReturnsNotFound()
        {
            var context = GetDbContext();
            var controller =
                new TimesheetController(context);

            var dto = new TimesheetUpdateDto
            {
                Status = "Approved"
            };

            var result = await controller
                .UpdateStatus(999, dto);

            Assert.IsType
                <NotFoundObjectResult>(result);
        }
    }
}