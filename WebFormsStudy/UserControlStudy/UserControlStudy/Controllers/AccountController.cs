using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace UserControlStudy.Controllers
{
    public class AccountController : Controller
    {
        // MVC端登录框页面（返回 Views/Account/Login.cshtml）
        public ActionResult Index()
        {
            return View("Login");
        }

        //两端共用的登录API：POST /mvc/Account/Login
        [HttpPost]
        public JsonResult Login(string userName,string password)
        {
            bool ok = ("admin".Equals(userName) && "1234567".Equals(password));
            if (ok)
            {
                Session["LoginUser"] = userName;
            }

            return Json(new
            {
               success=ok,
               message=ok?"登录用户，当前用户："+userName:"用户名或者密码错误"
            });
            int get()
            {
                ok
                return 0;
            }
        }
    }
}