using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EasypayAPI.Controllers;
using EasypayAPI.Data;
using EasypayAPI.DTOs;
using EasypayAPI.Models;

namespace EasypayAPI.Tests
{
    public class BenefitControllerTests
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
            SetupWithBenefitAsync()
        {
            var (context, employeeId) =
                await SetupAsync();

            var benefit = new Benefit
            {
                EmployeeId = employeeId,
                BenefitType = "Health",
                Amount = 5000,
                Description = "Health Insurance",
                EffectiveDate = DateTime.Now,
                Status = "Active",
                CreatedAt = DateTime.Now
            };
            context.Benefits.Add(benefit);
            await context.SaveChangesAsync();

            return (context, employeeId,
                benefit.BenefitId);
        }

        // TEST 1: Get All Benefits
        [Fact]
        public async Task GetAll_ReturnsOk()
        {
            var (context, _) =
                await SetupAsync();
            var controller =
                new BenefitController(context);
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
                new BenefitController(context);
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

        // TEST 3: Create Benefit
        [Fact]
        public async Task Create_ValidData_ReturnsOk()
        {
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new BenefitController(context);

            var dto = new BenefitCreateDto
            {
                EmployeeId = employeeId,
                BenefitType = "Health",
                Amount = 5000,
                Description = "Health Insurance",
                EffectiveDate = DateTime.Now
            };

            var result = await controller
                .Create(dto);

            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 4: Create Benefit Status Active
        [Fact]
        public async Task Create_StatusDefaultActive()
        {
            var (context, employeeId) =
                await SetupAsync();
            var controller =
                new BenefitController(context);

            var dto = new BenefitCreateDto
            {
                EmployeeId = employeeId,
                BenefitType = "Transport",
                Amount = 2000,
                Description = "Travel Allowance",
                EffectiveDate = DateTime.Now
            };

            await controller.Create(dto);

            var benefit = await context
                .Benefits
                .FirstOrDefaultAsync(b =>
                    b.EmployeeId == employeeId);

            Assert.NotNull(benefit);
            Assert.Equal("Active",
                benefit.Status);
        }

        // TEST 5: Update Benefit
        [Fact]
        public async Task Update_ValidId_ReturnsOk()
        {
            var (context, _, benefitId) =
                await SetupWithBenefitAsync();
            var controller =
                new BenefitController(context);

            var dto = new BenefitUpdateDto
            {
                Amount = 6000,
                Description = "Updated Health Insurance",
                Status = "Active"
            };

            var result = await controller
                .Update(benefitId, dto);

            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 6: Update Invalid Benefit
        [Fact]
        public async Task Update_InvalidId_ReturnsNotFound()
        {
            var context = GetDbContext();
            var controller =
                new BenefitController(context);

            var dto = new BenefitUpdateDto
            {
                Amount = 6000,
                Status = "Active"
            };

            var result = await controller
                .Update(999, dto);

            Assert.IsType
                <NotFoundObjectResult>(result);
        }

        // TEST 7: Update Benefit Amount
        [Fact]
        public async Task Update_AmountUpdated()
        {
            var (context, _, benefitId) =
                await SetupWithBenefitAsync();
            var controller =
                new BenefitController(context);

            var dto = new BenefitUpdateDto
            {
                Amount = 7500,
                Status = "Active"
            };

            await controller.Update(
                benefitId, dto);

            var benefit = await context
                .Benefits
                .FindAsync(benefitId);

            Assert.NotNull(benefit);
            Assert.Equal(7500, benefit.Amount);
        }
    }
}