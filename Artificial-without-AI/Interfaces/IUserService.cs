using Artificial_without_AI.Models;

namespace Artificial_without_AI.Interfaces
{
    public interface IUserService
    {
        //判断用户名是否存在
        Task<bool> IsUsernameExistAsync(string Username);
        //判断邮箱是否存在
        Task<bool> IsEmailExistAsync(string Email);
        //判断手机号是否存在
        Task<bool> IsPhoneExistAsync(string Phone);
        //判断验证码是否正确
        Task<bool> IsCaptchaValidAsync(string Captcha);
        //获取当前登录的用户实体
        Task<User?> GetCurrentLoginUserAsync();
    }
}
