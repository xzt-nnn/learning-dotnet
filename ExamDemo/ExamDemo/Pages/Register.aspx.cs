// 文件路径：/Pages/Register.aspx.cs
using System;
using System.Web.UI;

namespace ExamDemo.Pages
{
    /// <summary>
    /// WebForms 注册页。
    /// 页面本身不做服务端业务处理，所有数据交互由 jQuery 调用 MVC 接口完成。
    /// </summary>
    public partial class Register : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 匿名页面，无需登录态与权限校验
        }
    }
}
