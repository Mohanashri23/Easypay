using EasypayAPI.Data;
using EasypayAPI.DTOs;
using EasypayAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace EasypayAPI.Services
{
    public class EmployeeService
    {
        private readonly EasypayDbContext _context;

        public EmployeeService(
            EasypayDbContext context)
        {
            _context = context;
        }

        // Get All Employees
        public async Task<List<EmployeeResponseDto>>
            GetAllAsync()
        {
            return await _context.Employees
                .Include(e => e.User)
                .Where(e => e.IsActive == true)
                .Select(e => new EmployeeResponseDto
                {
                    EmployeeId = e.EmployeeId,
                    UserId = e.UserId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Gender = e.Gender,
                    DateOfBirth = e.DateOfBirth,
                    Department = e.Department,
                    Designation = e.Designation,
                    EmploymentType = e.EmploymentType,
                    DateOfJoining = e.DateOfJoining,
                    BasicSalary = e.BasicSalary,
                    Phone = e.Phone,
                    Address = e.Address,
                    EmergencyContact = e.EmergencyContact,
                    BankAccountNumber = e.BankAccountNumber,
                    PAN_Number = e.PAN_Number,
                    ManagerId = e.ManagerId,
                    IsActive = e.IsActive,
                    Email = e.User!.Email,
                    Username = e.User.Username,
                    Role = e.User.Role
                })
                .ToListAsync();
        }

        // Get Employee By Id
        public async Task<EmployeeResponseDto?>
            GetByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.User)
                .Where(e => e.EmployeeId == id
                    && e.IsActive == true)
                .Select(e => new EmployeeResponseDto
                {
                    EmployeeId = e.EmployeeId,
                    UserId = e.UserId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Gender = e.Gender,
                    DateOfBirth = e.DateOfBirth,
                    Department = e.Department,
                    Designation = e.Designation,
                    EmploymentType = e.EmploymentType,
                    DateOfJoining = e.DateOfJoining,
                    BasicSalary = e.BasicSalary,
                    Phone = e.Phone,
                    Address = e.Address,
                    EmergencyContact = e.EmergencyContact,
                    BankAccountNumber = e.BankAccountNumber,
                    PAN_Number = e.PAN_Number,
                    ManagerId = e.ManagerId,
                    IsActive = e.IsActive,
                    Email = e.User!.Email,
                    Username = e.User.Username,
                    Role = e.User.Role
                })
                .FirstOrDefaultAsync();
        }

        // Create Employee
        public async Task<(bool success,
            string message, int employeeId)>
            CreateAsync(EmployeeCreateDto dto)
        {
            // Check email exists
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Email == dto.Email);

            if (existingUser != null)
                return (false,
                    "Email already exists", 0);

            // Check username exists
            var existingUsername = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Username == dto.Username);

            if (existingUsername != null)
                return (false,
                    "Username already exists", 0);

            // Create User
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = HashPassword(
                    dto.Password),
                Role = dto.Role,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Create Employee
            var employee = new Employee
            {
                UserId = user.UserId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                Department = dto.Department,
                Designation = dto.Designation,
                EmploymentType = dto.EmploymentType,
                DateOfJoining = dto.DateOfJoining,
                BasicSalary = dto.BasicSalary,
                Phone = dto.Phone,
                Address = dto.Address,
                EmergencyContact = dto.EmergencyContact,
                BankAccountNumber = dto.BankAccountNumber,
                PAN_Number = dto.PAN_Number,
                ManagerId = dto.ManagerId,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // Add Audit Log
            _context.AuditLogs.Add(new AuditLog
            {
                UserId = user.UserId,
                Action = "Created Employee " +
                    dto.FirstName + " " + dto.LastName,
                TableAffected = "Employees",
                RecordId = employee.EmployeeId,
                Timestamp = DateTime.Now
            });
            await _context.SaveChangesAsync();

            return (true,
                "Employee created successfully",
                employee.EmployeeId);
        }

        // Update Employee
        public async Task<(bool success,
            string message)>
            UpdateAsync(int id, EmployeeUpdateDto dto)
        {
            var employee = await _context.Employees
                .FindAsync(id);

            if (employee == null)
                return (false, "Employee not found");

            if (dto.FirstName != null)
                employee.FirstName = dto.FirstName;
            if (dto.LastName != null)
                employee.LastName = dto.LastName;
            if (dto.Gender != null)
                employee.Gender = dto.Gender;
            if (dto.DateOfBirth != null)
                employee.DateOfBirth = dto.DateOfBirth;
            if (dto.Department != null)
                employee.Department = dto.Department;
            if (dto.Designation != null)
                employee.Designation = dto.Designation;
            if (dto.EmploymentType != null)
                employee.EmploymentType =
                    dto.EmploymentType;
            if (dto.DateOfJoining != null)
                employee.DateOfJoining =
                    dto.DateOfJoining;
            if (dto.BasicSalary != null)
                employee.BasicSalary = dto.BasicSalary;
            if (dto.Phone != null)
                employee.Phone = dto.Phone;
            if (dto.Address != null)
                employee.Address = dto.Address;
            if (dto.EmergencyContact != null)
                employee.EmergencyContact =
                    dto.EmergencyContact;
            if (dto.BankAccountNumber != null)
                employee.BankAccountNumber =
                    dto.BankAccountNumber;
            if (dto.PAN_Number != null)
                employee.PAN_Number = dto.PAN_Number;
            if (dto.ManagerId != null)
                employee.ManagerId = dto.ManagerId;

            await _context.SaveChangesAsync();

            return (true,
                "Employee updated successfully");
        }

        // Delete Employee (Soft Delete)
        public async Task<(bool success,
            string message)> DeleteAsync(int id)
        {
            var employee = await _context.Employees
                .FindAsync(id);

            if (employee == null)
                return (false, "Employee not found");

            employee.IsActive = false;
            await _context.SaveChangesAsync();

            return (true,
                "Employee deactivated successfully");
        }

        // Hash Password
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8
                .GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}