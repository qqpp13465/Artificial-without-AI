using System.ComponentModel.DataAnnotations;

namespace Artificial_without_AI.Models.Dtos.LoginDtos
{
    public class RegisterByPhoneDto
    {
        [Required(ErrorMessage = "手机号不能为空")]
        [Phone(ErrorMessage = "手机号格式不正确")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "验证码不能为空")]
        public string Captcha { get; set; } = string.Empty;

        [Range(typeof(bool), "true", "true", ErrorMessage = "必须同意服务条款才能注册")]
        public bool AgreeToTerms { get; set; }
    }
}
