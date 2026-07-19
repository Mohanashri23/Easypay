using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EasypayAPI.Controllers;
using EasypayAPI.Data;
using EasypayAPI.DTOs;
using EasypayAPI.Models;

namespace EasypayAPI.Tests
{
    public class LeaveControllerTests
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
            SetupWithLeaveAsync()
        {
            var (context, employeeId) =
                await SetupAsync();

            var leave = new LeaveRequest
            {
                EmployeeId = employeeId,
                LeaveType = "Sick",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(2),
                TotalDays = 3,
                Reason = "Fever",
                Status = "Pending",
                CreatedAt = DateTime.Now
            };
            context.LeaveRequests.Add(leave);
            await context.SaveChangesAsync();

            return (context, employeeId,
                leave.LeaveId);
        }

        // TEST 1: Get All Leaves
        [Fact]
        public async Task GetAll_ReturnsOk()
        {
            // Arrange
            var (context, _) =
                await SetupAsync();
            var controller =
                new LeaveController(context);
            var pagination = new PaginationDto
            {
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await controller
                .GetAll(pagination);

            // Assert
            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 2: Get Leaves By Employee
        [Fact]
        public async Task GetByEmployee_ValidId_ReturnsOk()
        {
            // Arrange
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new LeaveController(context);
            var pagination = new PaginationDto
            {
                PageNumber = 1,
                PageSize = 10
            };

            // Act
            var result = await controller
                .GetByEmployee(
                    employeeId, pagination);

            // Assert
            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 3: Create Leave Request
        [Fact]
        public async Task Create_ValidData_ReturnsOk()
        {
            // Arrange
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new LeaveController(context);

            var dto = new LeaveCreateDto
            {
                EmployeeId = employeeId,
                LeaveType = "Sick",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(2),
                Reason = "Fever"
            };

            // Act
            var result = await controller
                .Create(dto);

            // Assert
            var okResult = Assert.IsType
                <OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        // TEST 4: Approve Leave
        [Fact]
        public async Task ApproveLeave_ValidId_ReturnsOk()
        {
            // Arrange
            var (context, _, leaveId) =
                await SetupWithLeaveAsync();
            var controller =
                new LeaveController(context);

            var dto = new LeaveUpdateDto
            {
                Status = "Approved",
                ApprovedBy = 1
            };

            // Act
            var result = await controller
                .ApproveLeave(leaveId, dto);

            // Assert
            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 5: Reject Leave
        [Fact]
        public async Task RejectLeave_ValidId_ReturnsOk()
        {
            // Arrange
            var (context, _, leaveId) =
                await SetupWithLeaveAsync();
            var controller =
                new LeaveController(context);

            var dto = new LeaveUpdateDto
            {
                Status = "Rejected",
                ApprovedBy = 1
            };

            // Act
            var result = await controller
                .ApproveLeave(leaveId, dto);

            // Assert
            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 6: Approve Invalid Leave
        [Fact]
        public async Task ApproveLeave_InvalidId_ReturnsNotFound()
        {
            // Arrange
            var context = GetDbContext();
            var controller =
                new LeaveController(context);

            var dto = new LeaveUpdateDto
            {
                Status = "Approved",
                ApprovedBy = 1
            };

            // Act
            var result = await controller
                .ApproveLeave(999, dto);

            // Assert
            Assert.IsType
                <NotFoundObjectResult>(result);
        }

        // TEST 7: Leave Total Days Calculation
        [Fact]
        public async Task Create_CheckTotalDays_Correct()
        {
            // Arrange
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new LeaveController(context);

            var startDate = new DateTime(
                2026, 6, 1);
            var endDate = new DateTime(
                2026, 6, 5);

            var dto = new LeaveCreateDto
            {
                EmployeeId = employeeId,
                LeaveType = "Casual",
                StartDate = startDate,
                EndDate = endDate,
                Reason = "Personal"
            };

            // Act
            var result = await controller
                .Create(dto);

            // Assert
            var okResult = Assert.IsType
                <OkObjectResult>(result);

            var leave = await context
                .LeaveRequests
                .FirstOrDefaultAsync(l =>
                    l.EmployeeId == employeeId);

            Assert.NotNull(leave);
            Assert.Equal(5, leave.TotalDays);
        }

        // TEST 8: Leave Status Default Pending
        [Fact]
        public async Task Create_StatusDefaultPending()
        {
            // Arrange
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new LeaveController(context);

            var dto = new LeaveCreateDto
            {
                EmployeeId = employeeId,
                LeaveType = "Annual",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(3),
                Reason = "Vacation"
            };

            // Act
            await controller.Create(dto);

            // Assert
            var leave = await context
                .LeaveRequests
                .FirstOrDefaultAsync(l =>
                    l.EmployeeId == employeeId);

            Assert.NotNull(leave);
            Assert.Equal("Pending", leave.Status);
        }
    }
}