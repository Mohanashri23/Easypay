using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EasypayAPI.Controllers;
using EasypayAPI.Data;
using EasypayAPI.DTOs;
using EasypayAPI.Models;
using EasypayAPI.Helpers;
using Microsoft.Extensions.Configuration;

namespace EasypayAPI.Tests
{
    public class AuthControllerTests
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

        private IConfiguration GetConfig()
        {
            var config = new Dictionary
                <string, string?>
            {
                ["JwtSettings:SecretKey"] =
                    "EasypaySecretKey@123456789!#$%^&*()",
                ["JwtSettings:Issuer"] =
                    "EasypayAPI",
                ["JwtSettings:Audience"] =
                    "EasypayClient",
                ["JwtSettings:ExpiryInMinutes"] =
                    "60"
            };
            return new ConfigurationBuilder()
                .AddInMemoryCollection(config)
                .Build();
        }

        // TEST 1: Register Success
        [Fact]
        public async Task Register_ValidData_ReturnsOk()
        {
            // Arrange
            var context = GetDbContext();
            var config = GetConfig();
            var jwtHelper = new JwtHelper(config);
            var controller = new AuthController(
                context, jwtHelper, config);

            var dto = new RegisterDto
            {
                Username = "testuser",
                Email = "test@easypay.com",
                Password = "Test@123",
                Role = "Employee"
            };

            // Act
            var result = await controller
                .Register(dto);

            // Assert
            var okResult = Assert.IsType
                <OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        // TEST 2: Register Duplicate Email
        [Fact]
        public async Task Register_DuplicateEmail_ReturnsBadRequest()
        {
            // Arrange
            var context = GetDbContext();
            var config = GetConfig();
            var jwtHelper = new JwtHelper(config);
            var controller = new AuthController(
                context, jwtHelper, config);

            // Add existing user
            context.Users.Add(new User
            {
                Username = "existing",
                Email = "test@easypay.com",
                PasswordHash = "hashedpwd",
                Role = "Employee",
                IsActive = true,
                CreatedAt = DateTime.Now
            });
            await context.SaveChangesAsync();

            var dto = new RegisterDto
            {
                Username = "testuser",
                Email = "test@easypay.com",
                Password = "Test@123",
                Role = "Employee"
            };

            // Act
            var result = await controller
                .Register(dto);

            // Assert
            Assert.IsType
                <BadRequestObjectResult>(result);
        }

        // TEST 3: Login Success
        [Fact]
        public async Task Login_ValidCredentials_ReturnsToken()
        {
            // Arrange
            var context = GetDbContext();
            var config = GetConfig();
            var jwtHelper = new JwtHelper(config);
            var controller = new AuthController(
                context, jwtHelper, config);

            // Register first
            var registerDto = new RegisterDto
            {
                Username = "admin",
                Email = "admin@easypay.com",
                Password = "Admin@123",
                Role = "Admin"
            };
            await controller.Register(registerDto);

            var loginDto = new LoginDto
            {
                Email = "admin@easypay.com",
                Password = "Admin@123"
            };

            // Act
            var result = await controller
                .Login(loginDto);

            // Assert
            var okResult = Assert.IsType
                <OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        // TEST 4: Login Wrong Password
        [Fact]
        public async Task Login_WrongPassword_ReturnsUnauthorized()
        {
            // Arrange
            var context = GetDbContext();
            var config = GetConfig();
            var jwtHelper = new JwtHelper(config);
            var controller = new AuthController(
                context, jwtHelper, config);

            // Register first
            var registerDto = new RegisterDto
            {
                Username = "admin",
                Email = "admin@easypay.com",
                Password = "Admin@123",
                Role = "Admin"
            };
            await controller.Register(registerDto);

            var loginDto = new LoginDto
            {
                Email = "admin@easypay.com",
                Password = "WrongPassword"
            };

            // Act
            var result = await controller
                .Login(loginDto);

            // Assert
            Assert.IsType
                <UnauthorizedObjectResult>(result);
        }

        // TEST 5: Login Wrong Email
        [Fact]
        public async Task Login_WrongEmail_ReturnsUnauthorized()
        {
            // Arrange
            var context = GetDbContext();
            var config = GetConfig();
            var jwtHelper = new JwtHelper(config);
            var controller = new AuthController(
                context, jwtHelper, config);

            var loginDto = new LoginDto
            {
                Email = "wrong@easypay.com",
                Password = "Admin@123"
            };

            // Act
            var result = await controller
                .Login(loginDto);

            // Assert
            Assert.IsType
                <UnauthorizedObjectResult>(result);
        }
    }
}