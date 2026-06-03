using System.ComponentModel.DataAnnotations;

namespace Artificial_without_AI.Models.Dtos.UserDtos
{
    public class ChangeUsernameDto
    {
        [Required(ErrorMessage = "用户名不能为空")]
        [MaxLength(10, ErrorMessage = "用户名最多10个字符")]
        public string NewUsername { get; set; } = string.Empty;
    }
}
