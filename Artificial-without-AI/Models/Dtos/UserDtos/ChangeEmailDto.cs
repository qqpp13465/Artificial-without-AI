using System.ComponentModel.DataAnnotations;

namespace Artificial_without_AI.Models.Dtos.UserDtos
{
    public class ChangeEmailDto
    {
        [Required(ErrorMessage = "请输入新邮箱")]
        [EmailAddress]
        public string NewEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "请输入验证码")]
        public string Captcha { get; set; } = string.Empty;
    }
}
