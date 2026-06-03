using System.ComponentModel.DataAnnotations;

namespace Artificial_without_AI.Models.Dtos.LoginDtos
{
    public class LoginByEmailDto
    {
        [Required(ErrorMessage = "邮箱不能为空")]
        [EmailAddress(ErrorMessage = "邮箱格式不正确")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "验证码不能为空")]
        public string Captcha { get; set; } = string.Empty;
    }
}
