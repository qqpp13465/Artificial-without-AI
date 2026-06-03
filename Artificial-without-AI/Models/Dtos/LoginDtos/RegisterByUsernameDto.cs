using System.ComponentModel.DataAnnotations;

namespace Artificial_without_AI.Models.Dtos.LoginDtos
{
    public class RegisterByUsernameDto
    {
        [Required(ErrorMessage = "用户名不能为空")]
        [MaxLength(10, ErrorMessage = "用户名最多10个字符")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "密码不能为空")]
        [MinLength(6, ErrorMessage = "密码最少6位")]
        [MaxLength(20, ErrorMessage = "密码最多20位")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "密码必须包含至少一个大写字母、一个小写字母和一个数字")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "确认密码不能为空")]
        [Compare(nameof(Password), ErrorMessage = "两次输入的密码不一致")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Range(typeof(bool), "true", "true", ErrorMessage = "必须同意服务条款才能注册")]
        public bool AgreeToTerms { get; set; }
    }
}
