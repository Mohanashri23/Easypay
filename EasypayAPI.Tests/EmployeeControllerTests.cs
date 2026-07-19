using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EasypayAPI.Controllers;
using EasypayAPI.Data;
using EasypayAPI.DTOs;
using EasypayAPI.Models;

namespace EasypayAPI.Tests
{
    public class EmployeeControllerTests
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
            SetupEmployeeAsync()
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

        // TEST 1: Get All Employees
        [Fact]
        public async Task GetAll_ReturnsOk()
        {
            // Arrange
            var (context, _) =
                await SetupEmployeeAsync();
            var controller =
                new EmployeeController(context);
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

        // TEST 2: Get Employee By Id
        [Fact]
        public async Task GetById_ValidId_ReturnsOk()
        {
            // Arrange
            var (context, employeeId) =
                await SetupEmployeeAsync();
            var controller =
                new EmployeeController(context);

            // Act
            var result = await controller
                .GetById(employeeId);

            // Assert
            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 3: Get Employee Invalid Id
        [Fact]
        public async Task GetById_InvalidId_ReturnsNotFound()
        {
            // Arrange
            var context = GetDbContext();
            var controller =
                new EmployeeController(context);

            // Act
            var result = await controller
                .GetById(999);

            // Assert
            Assert.IsType
                <NotFoundObjectResult>(result);
        }

        // TEST 4: Create Employee
        [Fact]
        public async Task Create_ValidData_ReturnsOk()
        {
            // Arrange
            var context = GetDbContext();
            var controller =
                new EmployeeController(context);

            var dto = new EmployeeCreateDto
            {
                Username = "john",
                Email = "john@easypay.com",
                Password = "John@123",
                Role = "Employee",
                FirstName = "John",
                LastName = "Smith",
                Gender = "Male",
                Department = "HR",
                Designation = "HR Manager",
                EmploymentType = "Full-time",
                DateOfJoining = DateTime.Now,
                BasicSalary = 60000
            };

            // Act
            var result = await controller
                .Create(dto);

            // Assert
            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 5: Update Employee
        [Fact]
        public async Task Update_ValidId_ReturnsOk()
        {
            // Arrange
            var (context, employeeId) =
                await SetupEmployeeAsync();
            var controller =
                new EmployeeController(context);

            var dto = new EmployeeUpdateDto
            {
                FirstName = "Sarah Updated",
                Department = "Finance"
            };

            // Act
            var result = await controller
                .Update(employeeId, dto);

            // Assert
            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 6: Update Invalid Employee
        [Fact]
        public async Task Update_InvalidId_ReturnsNotFound()
        {
            // Arrange
            var context = GetDbContext();
            var controller =
                new EmployeeController(context);

            var dto = new EmployeeUpdateDto
            {
                FirstName = "Test"
            };

            // Act
            var result = await controller
                .Update(999, dto);

            // Assert
            Assert.IsType
                <NotFoundObjectResult>(result);
        }

        // TEST 7: Delete Employee
        [Fact]
        public async Task Delete_ValidId_ReturnsOk()
        {
            // Arrange
            var (context, employeeId) =
                await SetupEmployeeAsync();
            var controller =
                new EmployeeController(context);

            // Act
            var result = await controller
                .Delete(employeeId);

            // Assert
            Assert.IsType
                <OkObjectResult>(result);
        }

        // TEST 8: Delete Invalid Employee
        [Fact]
        public async Task Delete_InvalidId_ReturnsNotFound()
        {
            // Arrange
            var context = GetDbContext();
            var controller =
                new EmployeeController(context);

            // Act
            var result = await controller
                .Delete(999);

            // Assert
            Assert.IsType
                <NotFoundObjectResult>(result);
        }
    }
}
