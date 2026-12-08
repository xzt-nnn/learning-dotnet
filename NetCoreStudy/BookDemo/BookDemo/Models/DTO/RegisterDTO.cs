using System.ComponentModel.DataAnnotations;

namespace BookDemo.Models.DTO
{
    public class RegisterDTO
    {
        [Length(3,20, ErrorMessage = "用户名长度必须在3到20个字符之间")]
        [Required(ErrorMessage = "用户名不能为空")]
        public string UserName { get; set; }=string.Empty;


        [Length(6,20, ErrorMessage = "密码长度必须在6到20个字符之间")]
        [Required(ErrorMessage = "密码不能为空")]
        public string Password { get; set; }=string.Empty;


        [Required(ErrorMessage = "确认密码不能为空")]
        [Compare("Password", ErrorMessage = "两次输入的密码不一致")]
        public string ConfirmPassword { get; set; } = string.Empty;


        [MaxLength(50, ErrorMessage = "昵称长度不能超过50个字符")]
        public string? Nickname { get; set; }=string.Empty;

        /**
         * ^：代表字符串的开头，就是从第一个字符开始算，不能前面多出别的文字
         * 1：第一个字符必须是1
         * [3-9]：中括号代表选其中一个，第二位只能是3~9之间的数字
         * \d：代表任意一个数字（0到9之间的）
         * {9}：前面这个\d有连续出现9次
         * &：代表字符串的结尾，到这里就结束，后面不能多字符
         */

        [RegularExpression(@"^1[3-9]\d{9}$", ErrorMessage = "手机号格式不正确")]
        [MaxLength(20, ErrorMessage = "手机号最多20位")]
        public string? Phone { get; set; }

        /**
         * A-Z：大写字母
         * a-z：小写字母
         * 0-9：数字
         * ._%+-：允许这几个符号
         * [A-Za-z0-9._%+-]+ ：的 + 代表[A-Za-z0-9._%+-]这部分不能为空
         * \. ： 正则里单独写 . 代表"任意字符"， \代表转义，这里代表就是一个普通英文点
         * [A-Za-z]{2,10} ： {2.10} 代表：最少2个字母，最多10个字母
         */
        [RegularExpression(@"^[A-Za-z0-9._%+-]{3,20}@[A-Za-z0-9.-]+\.[A-Za-z]{2,10}$", ErrorMessage = "邮箱格式不正确")]
        [MaxLength(100, ErrorMessage = "邮箱最多100位")]
        public string? Email { get; set; }
    }
}
