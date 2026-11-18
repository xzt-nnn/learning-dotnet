using System.Web.Mvc;
using UserControlStudy.Models;

namespace UserControlStudy.Views
{
    // 固定绑定 HelloCardModel：ascx 的 Inherits 只写这个普通类名即可
    public class HelloCardViewUserControl : ViewUserControl<HelloCardModel>
    {
    }
}
