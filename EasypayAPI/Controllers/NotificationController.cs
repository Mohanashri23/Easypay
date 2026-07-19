using Asp.Versioning;
using EasypayAPI.Data;
using EasypayAPI.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EasypayAPI.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly EasypayDbContext _context;

        public NotificationController(
            EasypayDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/Notification/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(
            int userId,
            [FromQuery] PaginationDto pagination)
        {
            try
            {
                var query = _context.Notifications
                    .Where(n => n.UserId == userId)
                    .OrderByDescending(n => n.CreatedAt);

                var totalRecords = await query
                    .CountAsync();
                var totalPages = (int)Math.Ceiling(
                    totalRecords /
                    (double)pagination.PageSize);

                var notifications = await query
                    .Skip((pagination.PageNumber - 1)
                        * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .ToListAsync();

                var unreadCount = await _context
                    .Notifications
                    .Where(n => n.UserId == userId
                        && n.IsRead == false)
                    .CountAsync();

                return Ok(new
                {
                    data = notifications,
                    unreadCount = unreadCount,
                    totalPages = totalPages,
                    totalRecords = totalRecords
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to get notifications",
                    error = ex.Message
                });
            }
        }

        // PUT: api/v1/Notification/{id}/read
        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(
            int id)
        {
            try
            {
                var notification = await _context
                    .Notifications
                    .FindAsync(id);

                if (notification == null)
                    return NotFound(new
                    {
                        message = "Notification not found"
                    });

                notification.IsRead = true;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Marked as read"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to update notification",
                    error = ex.Message
                });
            }
        }

        // PUT: api/v1/Notification/user/{userId}/readall
        [HttpPut("user/{userId}/readall")]
        public async Task<IActionResult> MarkAllAsRead(
            int userId)
        {
            try
            {
                var notifications = await _context
                    .Notifications
                    .Where(n => n.UserId == userId
                        && n.IsRead == false)
                    .ToListAsync();

                foreach (var n in notifications)
                {
                    n.IsRead = true;
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "All marked as read"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to update notifications",
                    error = ex.Message
                });
            }
        }

        // DELETE: api/v1/Notification/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var notification = await _context
                    .Notifications
                    .FindAsync(id);

                if (notification == null)
                    return NotFound(new
                    {
                        message = "Notification not found"
                    });

                _context.Notifications.Remove(notification);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Notification deleted"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to delete notification",
                    error = ex.Message
                });
            }
        }
    }
}