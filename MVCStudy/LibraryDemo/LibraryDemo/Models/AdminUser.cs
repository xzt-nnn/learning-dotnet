using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryDemo.Models
{
    [Table("AdminUser")]
    public class AdminUser
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "登录名")]
        public string UserName { get; set; }

        // 存的是 PBKDF2 哈希，不是明文
        [Required]
        [StringLength(200)]
        public string PasswordHash { get; set; }

        [StringLength(50)]
        [Display(Name = "姓名")]
        public string DisplayName { get; set; }

        [Display(Name = "启用")]
        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        [Display(Name = "最后登录")]
        public DateTime? LastLoginAt { get; set; }
    }
}