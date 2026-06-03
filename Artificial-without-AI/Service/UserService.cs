using Artificial_without_AI.Interfaces;
using Artificial_without_AI.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Artificial_without_AI.Service
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public UserService(AppDbContext db, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<User?> GetCurrentLoginUserAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return null;

            return await _db.Users.FirstOrDefaultAsync(u => u.Id.ToString() == userId);
        }
        public async Task<bool> IsCaptchaValidAsync(string Captcha)
        {
            //这里的验证码应该是通过邮件发送给用户的，但我们没有实现邮件发送功能，所以暂时用一个固定的验证码来模拟验证过程
            return Captcha == "1234";
        }
        public async Task<bool> IsUsernameExistAsync(string Username)
        {
            return await _db.Users.AnyAsync(u => u.Username == Username);
        }
        public async Task<bool> IsEmailExistAsync(string Email)
        {
            return await _db.Users.AnyAsync(u => u.Email == Email);
        }
        public async Task<bool> IsPhoneExistAsync(string Phone)
        {
            return await _db.Users.AnyAsync(u => u.Phone == Phone);
        }
    }
}
