// 文件路径：/Models/DTO/LinkAddRequest.cs
using System.ComponentModel.DataAnnotations;

namespace ExamDemo.Models.DTO
{
    /// <summary>新增链接请求</summary>
    public class LinkAddRequest
    {
        [Required(ErrorMessage = "链接名称不能为空")]
        [StringLength(200, ErrorMessage = "链接名称不能超过200个字")]
        public string LinkName { get; set; }

        [Required(ErrorMessage = "唯一标识不能为空")]
        [StringLength(200, ErrorMessage = "唯一标识不能超过200个字符")]
        public string LinkCode { get; set; }

        [Required(ErrorMessage = "访问地址不能为空")]
        [StringLength(1000, ErrorMessage = "访问地址不能超过1000个字符")]
        public string Url { get; set; }
    }
}