using System.ComponentModel.DataAnnotations;

namespace Artificial_without_AI.Models.Dtos.UserDtos
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "请输入旧密码")]
        public string OldPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "请输入新密码")]
        [MinLength(6, ErrorMessage = "密码最少6位")]
        [MaxLength(20, ErrorMessage = "密码最多20位")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "密码必须包含至少一个大写字母、一个小写字母和一个数字")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "确认密码不能为空")]
        [Compare(nameof(NewPassword), ErrorMessage = "两次输入的密码不一致")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
