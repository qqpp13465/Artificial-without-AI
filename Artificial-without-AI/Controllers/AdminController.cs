using Artificial_without_AI.Interfaces;
using Artificial_without_AI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Artificial_without_AI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ILogger<AdminController> _logger;
        private readonly ILogService _logService;
        public AdminController(AppDbContext db, ILogger<AdminController> logger, ILogService logService)
        {
            _db = db;
            _logger = logger;
            _logService = logService;
        }

        //管理员查询所有用户（分页）
        [HttpGet("all-users")]
        public async Task<IActionResult> GetAllUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var total = await _db.Users.CountAsync();
            var users = await _db.Users
                .OrderByDescending(u => u.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new User
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    Phone = u.Phone,
                    AvatarUrl = u.AvatarUrl
                }).ToListAsync();
            _logger.LogInformation("管理员查询了所有用户，共 {Count} 条", total);
            return Ok(new { Total = total, Page = page, PageSize = pageSize, Data = users });
        }

        //管理员禁用/启用用户
        [HttpPost("toggle-user-status")]
        public async Task<IActionResult> ToggleUserStatus(int userId)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return BadRequest("用户不存在");

            user.IsDisabled = !user.IsDisabled;
            await _db.SaveChangesAsync();
            var status = user.IsDisabled ? "禁用" : "启用";
            _logger.LogInformation("管理员修改了用户 {UserId} 的状态为 {Status}", userId, status);
            await _logService.AddLogAsync("AdminToggleUser", $"管理员将用户 {userId}({user.Username}) 状态改为 {status}", userId: null, username: "Admin");
            return Ok("用户状态修改成功");
        }

        //修改用户角色
        [HttpPost("change-user-role")]
        public async Task<IActionResult> ChangeUserRole(int userId, string newRole)
        {
            if (newRole != "User" && newRole != "Admin") return BadRequest("角色只能为 User 或 Admin");
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return BadRequest("用户不存在");

            user.Identity = newRole;
            await _db.SaveChangesAsync();
            _logger.LogInformation("管理员修改了用户 {UserId} 的角色为 {NewRole}", userId, newRole);
            await _logService.AddLogAsync("AdminChangeRole", $"管理员将用户 {userId}({user.Username}) 角色改为 {newRole}", userId: null, username: "Admin");
            return Ok("用户角色修改成功");
        }

        //查询操作日志（支持筛选和分页）
        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs(
            [FromQuery] string? action = null,
            [FromQuery] DateTime? from = null,
            [FromQuery] DateTime? to = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            var logs = await _logService.GetLogsAsync(action, from, to, page, pageSize);
            var total = await _logService.GetLogsCountAsync(action, from, to);
            _logger.LogInformation("管理员查询了操作日志，共 {Count} 条", total);
            return Ok(new
            {
                Total = total,
                Page = page,
                PageSize = pageSize,
                Data = logs
            });
        }
    }
}
