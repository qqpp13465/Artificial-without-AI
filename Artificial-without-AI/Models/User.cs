namespace Artificial_without_AI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Identity { get; set; } = "User";//用户身份标识，分为普通用户和管理员,默认是普通用户
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;//头像地址
        public bool IsDisabled { get; set; } = false;//用户是否被禁用
    }
}