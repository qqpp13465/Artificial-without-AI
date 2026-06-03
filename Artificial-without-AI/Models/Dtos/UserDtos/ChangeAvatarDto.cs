using System.ComponentModel.DataAnnotations;

namespace Artificial_without_AI.Models.Dtos.UserDtos
{
    public class ChangeAvatarDto
    {
        [Required(ErrorMessage = "请输入新的头像URL")]
        [Url(ErrorMessage = "请输入有效的 URL 地址")]
        public string NewAvatarUrl { get; set; } = string.Empty;
    }
}
