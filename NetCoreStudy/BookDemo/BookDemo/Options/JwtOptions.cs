using System.ComponentModel.DataAnnotations;

namespace BookDemo.Options;

public class JwtOptions
{
    [Required(ErrorMessage = "Jwt:SecretKey 不能为空")]
    [MinLength(32, ErrorMessage = "Jwt:SecretKey 至少 32 个字符")]
    public string SecretKey { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jwt:Issuer 不能为空")]
    public string Issuer { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jwt:Audience 不能为空")]
    public string Audience { get; set; } = string.Empty;

    [Range(1, 1440, ErrorMessage = "Jwt:ExpireMinutes 应在 1 到 1440 之间")]
    public int ExpireMinutes { get; set; }
}

