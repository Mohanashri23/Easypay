using Asp.Versioning;
using EasypayAPI.Data;
using EasypayAPI.DTOs;
using EasypayAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace EasypayAPI.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly EasypayDbContext _context;

        public EmployeeController(
            EasypayDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/employee
        [HttpGet]
        [Authorize(Roles =
            "Admin,Manager,PayrollProcessor")]
        public async Task<IActionResult> GetAll(
            [FromQuery] PaginationDto pagination,
            [FromQuery] string? search = null,
            [FromQuery] string? department = null,
            [FromQuery] string? employmentType = null,
            [FromQuery] string? designation = null,
            [FromQuery] int? managerId = null)
        {
            try
            {
                var query = _context.Employees
                    .Include(e => e.User)
                    .Where(e => e.IsActive == true);

                if (!string.IsNullOrEmpty(search))
                    query = query.Where(e =>
                        e.FirstName.Contains(search) ||
                        e.LastName.Contains(search) ||
                        e.User!.Email.Contains(search));

                if (!string.IsNullOrEmpty(department))
                    query = query.Where(e =>
                        e.Department == department);

                if (!string.IsNullOrEmpty(employmentType))
                    query = query.Where(e =>
                        e.EmploymentType == employmentType);

                if (!string.IsNullOrEmpty(designation))
                    query = query.Where(e =>
                        e.Designation == designation);

                if (managerId.HasValue)
                    query = query.Where(e =>
                        e.ManagerId == managerId.Value);

                var totalRecords = await query
                    .CountAsync();
                var totalPages = (int)Math.Ceiling(
                    totalRecords /
                    (double)pagination.PageSize);

                var employees = await query
                    .Skip((pagination.PageNumber - 1)
                        * pagination.PageSize)
                    .Take(pagination.PageSize)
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
                        EmergencyContact =
                            e.EmergencyContact,
                        BankAccountNumber =
                            e.BankAccountNumber,
                        PAN_Number = e.PAN_Number,
                        ManagerId = e.ManagerId,
                        IsActive = e.IsActive,
                        Email = e.User!.Email,
                        Username = e.User.Username,
                        Role = e.User.Role
                    })
                    .ToListAsync();

                return Ok(new
                    PagedResponseDto<EmployeeResponseDto>
                {
                    Data = employees,
                    PageNumber = pagination.PageNumber,
                    PageSize = pagination.PageSize,
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    HasNextPage = pagination.PageNumber
                        < totalPages,
                    HasPreviousPage =
                        pagination.PageNumber > 1
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to get employees",
                    error = ex.Message
                });
            }
        }

        // GET: api/v1/employee/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            int id)
        {
            try
            {
                var employee = await _context.Employees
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
                        EmergencyContact =
                            e.EmergencyContact,
                        BankAccountNumber =
                            e.BankAccountNumber,
                        PAN_Number = e.PAN_Number,
                        ManagerId = e.ManagerId,
                        IsActive = e.IsActive,
                        Email = e.User!.Email,
                        Username = e.User.Username,
                        Role = e.User.Role
                    })
                    .FirstOrDefaultAsync();

                if (employee == null)
                    return NotFound(new
                    {
                        message = "Employee not found"
                    });

                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to get employee",
                    error = ex.Message
                });
            }
        }

        // POST: api/v1/employee
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] EmployeeCreateDto dto)
        {
            try
            {
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u =>
                        u.Email == dto.Email);

                if (existingUser != null)
                    return BadRequest(new
                    {
                        message = "Email already exists"
                    });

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
                    EmergencyContact =
                        dto.EmergencyContact,
                    BankAccountNumber =
                        dto.BankAccountNumber,
                    PAN_Number = dto.PAN_Number,
                    ManagerId = dto.ManagerId,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();

                _context.AuditLogs.Add(new AuditLog
                {
                    UserId = user.UserId,
                    Action = "Created Employee " +
                        dto.FirstName + " " +
                        dto.LastName,
                    TableAffected = "Employees",
                    RecordId = employee.EmployeeId,
                    Timestamp = DateTime.Now
                });
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message =
                        "Employee created successfully",
                    employeeId = employee.EmployeeId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message =
                        "Failed to create employee",
                    error = ex.Message
                });
            }
        }

        // PUT: api/v1/employee/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] EmployeeUpdateDto dto)
        {
            try
            {
                var employee = await _context.Employees
                    .FindAsync(id);

                if (employee == null)
                    return NotFound(new
                    {
                        message = "Employee not found"
                    });

                if (dto.FirstName != null)
                    employee.FirstName = dto.FirstName;
                if (dto.LastName != null)
                    employee.LastName = dto.LastName;
                if (dto.Gender != null)
                    employee.Gender = dto.Gender;
                if (dto.DateOfBirth != null)
                    employee.DateOfBirth =
                        dto.DateOfBirth;
                if (dto.Department != null)
                    employee.Department = dto.Department;
                if (dto.Designation != null)
                    employee.Designation =
                        dto.Designation;
                if (dto.EmploymentType != null)
                    employee.EmploymentType =
                        dto.EmploymentType;
                if (dto.DateOfJoining != null)
                    employee.DateOfJoining =
                        dto.DateOfJoining;
                if (dto.BasicSalary != null)
                    employee.BasicSalary =
                        dto.BasicSalary;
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

                return Ok(new
                {
                    message =
                        "Employee updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message =
                        "Failed to update employee",
                    error = ex.Message
                });
            }
        }

        // DELETE: api/v1/employee/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var employee = await _context.Employees
                    .FindAsync(id);

                if (employee == null)
                    return NotFound(new
                    {
                        message = "Employee not found"
                    });

                employee.IsActive = false;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message =
                        "Employee deactivated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message =
                        "Failed to delete employee",
                    error = ex.Message
                });
            }
        }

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