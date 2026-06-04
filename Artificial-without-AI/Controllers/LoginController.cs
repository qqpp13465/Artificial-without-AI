using Artificial_without_AI.Helper;
using Artificial_without_AI.Interfaces;
using Artificial_without_AI.Models;
using Artificial_without_AI.Models.Dtos.LoginDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Artificial_without_AI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly AppDbContext _db;
        private readonly JwtHelper _jwtHelper;
        private readonly ILogger<LoginController> _logger;
        private readonly ILogService _logService;
        public LoginController(IUserService userService, AppDbContext db, JwtHelper jwtHelper, ILogger<LoginController> logger, ILogService logService)
        {
            _userService = userService;
            _db = db;
            _jwtHelper = jwtHelper;
            _logger = logger;
            _logService = logService;
        }

        //用户名注册
        [HttpPost("register")]
        public async Task<IActionResult> Register_Username(RegisterByUsernameDto dto)
        {
            if (await _userService.IsUsernameExistAsync(dto.Username)) return BadRequest("用户名已存在");

            User user = new User
            {
                Username = dto.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            _logger.LogInformation("用户 {Username} 注册成功", dto.Username);
            await _logService.AddLogAsync("Register", $"用户名注册: {dto.Username}", user.Id, user.Username);
            return Ok("用户注册成功");
        }

        //邮箱注册
        [HttpPost("register_email")]
        public async Task<IActionResult> Register_Email(RegisterByEmailDto dto)
        {
            if (await _userService.IsEmailExistAsync(dto.Email)) return BadRequest("邮箱已存在");
            if (!await _userService.IsCaptchaValidAsync(dto.Captcha)) return BadRequest("验证码错误");

            User user = new User
            {
                Email = dto.Email,
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            _logger.LogInformation("用户 {Email} 注册成功", dto.Email);
            await _logService.AddLogAsync("Register", $"邮箱注册: {dto.Email}", user.Id, dto.Email);
            return Ok("用户注册成功");
        }

        //手机号注册
        [HttpPost("register_phone")]
        public async Task<IActionResult> Register_Phone(RegisterByPhoneDto dto)
        {
            if (await _userService.IsPhoneExistAsync(dto.Phone)) return BadRequest("手机号已存在");
            if (!await _userService.IsCaptchaValidAsync(dto.Captcha)) return BadRequest("验证码错误");

            User user = new User
            {
                Phone = dto.Phone,
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            _logger.LogInformation("用户 {Phone} 注册成功", dto.Phone);
            await _logService.AddLogAsync("Register", $"手机号注册: {dto.Phone}", user.Id, dto.Phone);
            return Ok("用户注册成功");
        }

        //用户名登录
        [HttpPost("login")]
        public async Task<IActionResult> Login_Username(LoginByUsernameDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (user != null && BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
            {
                if (user.IsDisabled) return BadRequest("账号已被禁用，请联系管理员");
                var token = _jwtHelper.GenerateToken(user);
                _logger.LogInformation("用户 {Username} 登录成功", dto.Username);
                await _logService.AddLogAsync("Login", $"用户名登录: {dto.Username}", user.Id, user.Username);
                return Ok(new {
                    Token = token,
                    message = "登录成功"
                });
            }
            return BadRequest("用户名或密码错误");
        }

        //邮箱登录
        [HttpPost("login_email")]
        public async Task<IActionResult> Login_Email(LoginByEmailDto dto)
        {
            if (!await _userService.IsEmailExistAsync(dto.Email)) return Ok("该邮箱未注册");
            if (!await _userService.IsCaptchaValidAsync(dto.Captcha)) return BadRequest("验证码错误");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user.IsDisabled) return BadRequest("账号已被禁用，请联系管理员");
            var token = _jwtHelper.GenerateToken(user);
            _logger.LogInformation("用户 {Email} 登录成功", dto.Email);
            await _logService.AddLogAsync("Login", $"邮箱登录: {dto.Email}", user.Id, user.Username);
            return Ok(new
            {
                Token = token,
                message = "登录成功"
            });
        }

        //手机号登录
        [HttpPost("login_phone")]
        public async Task<IActionResult> Login_Phone(LoginByPhoneDto dto)
        {
            if (!await _userService.IsPhoneExistAsync(dto.Phone)) return Ok("该手机号未注册");
            if (!await _userService.IsCaptchaValidAsync(dto.Captcha)) return BadRequest("验证码错误");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Phone == dto.Phone);
            if (user.IsDisabled) return BadRequest("账号已被禁用，请联系管理员");
            var token = _jwtHelper.GenerateToken(user);
            _logger.LogInformation("用户 {Phone} 登录成功", dto.Phone);
            await _logService.AddLogAsync("Login", $"手机号登录: {dto.Phone}", user.Id, user.Username);
            return Ok(new
            {
                Token = token,
                message = "登录成功"
            });
        }

        //通过邮箱找回密码
        [HttpPost("reset_email")]
        public async Task<IActionResult> ResetPwdByEmail(ResetPwdByEmailDto dto)
        {
            if (!await _userService.IsEmailExistAsync(dto.Email)) return Ok("该邮箱未注册");
            if (!await _userService.IsCaptchaValidAsync(dto.Captcha)) return BadRequest("验证码错误");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _db.SaveChangesAsync();
            _logger.LogInformation("用户 {Email} 密码重置成功", dto.Email);
            await _logService.AddLogAsync("ResetPwd", $"通过邮箱重置密码: {dto.Email}", user.Id, user.Username);
            return Ok("密码重置成功");
        }

        //通过手机号找回密码
        [HttpPost("reset_phone")]
        public async Task<IActionResult> ResetPwdByPhone(ResetPwdByPhoneDto dto)
        {
            if (!await _userService.IsPhoneExistAsync(dto.Phone)) return Ok("该手机号未注册");
            if (!await _userService.IsCaptchaValidAsync(dto.Captcha)) return BadRequest("验证码错误");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Phone == dto.Phone);
            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _db.SaveChangesAsync();
            _logger.LogInformation("用户 {Phone} 密码重置成功", dto.Phone);
            await _logService.AddLogAsync("ResetPwd", $"通过手机号重置密码: {dto.Phone}", user.Id, user.Username);
            return Ok("密码重置成功");
        }

    }
}
