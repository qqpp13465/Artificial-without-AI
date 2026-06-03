using Artificial_without_AI.Interfaces;
using Artificial_without_AI.Models;
using Artificial_without_AI.Models.Dtos.UserDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Artificial_without_AI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BasicController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IUserService _userService;
        private readonly ILogger<BasicController> _logger;
        private readonly ILogService _logService;
        public BasicController(AppDbContext db, IUserService userService, ILogger<BasicController> logger, ILogService logService)
        {
            _db = db;
            _userService = userService;
            _logger = logger;
            _logService = logService;
        }
        //未实现功能：
        //1.角色管理：管理员可以分配用户角色（如管理员、普通用户），不同角色拥有不同权限

        //查询个人信息
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var user = await _userService.GetCurrentLoginUserAsync();
            if (user == null)
            {
                _logger.LogWarning("用户登录状态异常，无法获取当前用户信息");
                return BadRequest("用户登录状态异常");
            }

            _logger.LogInformation("用户ID：{UserId}，成功获取当前用户信息", user.Id);
            return Ok(new User
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Phone = user.Phone,
                AvatarUrl = user.AvatarUrl
            });
        }

        //修改手机号
        [HttpPost("change-phone")]
        public async Task<IActionResult> ChangePhone(ChangePhoneDto dto)
        {
            var user = await _userService.GetCurrentLoginUserAsync();
            if (user == null)
            {
                _logger.LogWarning("用户登录状态异常，无法修改手机号");
                return BadRequest("用户登录状态异常");
            }
            if (!await _userService.IsCaptchaValidAsync(dto.Captcha)) return BadRequest("验证码错误");
            if (await _userService.IsPhoneExistAsync(dto.NewPhone)) return BadRequest("手机号已存在");

            user.Phone = dto.NewPhone;
            await _db.SaveChangesAsync();
            _logger.LogInformation("用户ID：{UserId}，成功修改手机号", user.Id);
            await _logService.AddLogAsync("ChangePhone", $"修改手机号为: {dto.NewPhone}", user.Id, user.Username);
            return Ok("手机号修改成功");
        }

        //修改邮箱
        [HttpPost("change-email")]
        public async Task<IActionResult> ChangeEmail(ChangeEmailDto dto)
        {
            var user = await _userService.GetCurrentLoginUserAsync();
            if (user == null) return BadRequest("用户登录状态异常");
            if (!await _userService.IsCaptchaValidAsync(dto.Captcha)) return BadRequest("验证码错误");
            if (await _userService.IsEmailExistAsync(dto.NewEmail)) return BadRequest("邮箱已存在");

            user.Email = dto.NewEmail;
            await _db.SaveChangesAsync();
            await _logService.AddLogAsync("ChangeEmail", $"修改邮箱为: {dto.NewEmail}", user.Id, user.Username);
            return Ok("邮箱修改成功");
        }

        //修改密码
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var user = await _userService.GetCurrentLoginUserAsync();
            if (user == null)
            {
                _logger.LogWarning("用户登录状态异常，无法修改密码");
                return BadRequest("用户登录状态异常");
            }
            if (!BCrypt.Net.BCrypt.Verify(dto.OldPassword, user.Password)) return BadRequest("原密码错误");

            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _db.SaveChangesAsync();
            _logger.LogInformation("用户ID：{UserId}，成功修改密码", user.Id);
            await _logService.AddLogAsync("ChangePassword", "修改了密码", user.Id, user.Username);
            return Ok("密码修改成功");
        }

        //修改用户名
        [HttpPost("change-username")]
        public async Task<IActionResult> ChangeUsername(ChangeUsernameDto dto)
        {
            var user = await _userService.GetCurrentLoginUserAsync();
            if (user == null)
            {
                _logger.LogWarning("用户登录状态异常，无法修改用户名");
                return BadRequest("用户登录状态异常");
            }
            if (await _userService.IsUsernameExistAsync(dto.NewUsername)) return BadRequest("用户名已存在");

            user.Username = dto.NewUsername;
            await _db.SaveChangesAsync();
            _logger.LogInformation("用户ID：{UserId}，成功修改用户名", user.Id);
            await _logService.AddLogAsync("ChangeUsername", $"修改用户名为: {dto.NewUsername}", user.Id, user.Username);
            return Ok("用户名修改成功");
        }

        //修改头像
        [HttpPost("change-avatar")]
        public async Task<IActionResult> ChangeAvatar(ChangeAvatarDto dto)
        {
            var user = await _userService.GetCurrentLoginUserAsync();
            if (user == null)
            {
                _logger.LogWarning("用户登录状态异常，无法修改头像");
                return BadRequest("用户登录状态异常");
            }

            user.AvatarUrl = dto.NewAvatarUrl;
            await _db.SaveChangesAsync();
            _logger.LogInformation("用户ID：{UserId}，成功修改头像", user.Id);
            await _logService.AddLogAsync("ChangeAvatar", "修改了头像", user.Id, user.Username);
            return Ok("头像修改成功");
        }

        //退出登录
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            _logger.LogInformation("用户成功退出登录");
            return Ok("退出登录成功");
        }

    }
}