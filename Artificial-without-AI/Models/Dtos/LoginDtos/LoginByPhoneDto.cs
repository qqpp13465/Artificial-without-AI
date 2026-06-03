using System.ComponentModel.DataAnnotations;

namespace Artificial_without_AI.Models.Dtos.LoginDtos
{
    public class LoginByPhoneDto
    {
        [Required(ErrorMessage = "手机号不能为空")]
        [Phone(ErrorMessage = "手机号格式不正确")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "验证码不能为空")]
        public string Captcha { get; set; } = string.Empty;
    }
}
