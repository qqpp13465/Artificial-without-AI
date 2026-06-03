using System.ComponentModel.DataAnnotations;

namespace Artificial_without_AI.Models.Dtos.UserDtos
{
    public class ChangePhoneDto
    {
        [Required(ErrorMessage = "请输入新手机号")]
        [Phone]
        public string NewPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "请输入验证码")]
        public string Captcha { get; set; } = string.Empty;
    }
}
