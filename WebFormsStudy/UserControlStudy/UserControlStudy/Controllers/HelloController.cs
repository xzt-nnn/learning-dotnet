using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UserControlStudy.Models;

namespace UserControlStudy.Controllers
{
    public class HelloController : Controller
    {
        // GET: Hello
        public ActionResult Index()
        {
            //MVC里面没有 ItemList属性，数据放在ViewData里传给视图
            ViewData["Fruit"] = new HelloCardModel { 
                CardTitle = "水果清单",
                Items = new List<string> { "苹果","香蕉","橘子"}
            };
            ViewData["Veg"] = new HelloCardModel { 
                CardTitle = "蔬菜清单",
                Items = new List<string> { "白菜","萝卜","土豆" }
            };
            ViewData["Toy"] = new HelloCardModel { 
                CardTitle = "玩具清单",
                Items = new List<string> { "钢铁侠","灭霸","灭建国" }
            };

            ViewData["Boy"] = new Groups
            {
                Name="男孩队",
                Members = new List<string> { "乐邦","裤衩","投敌","错哥"}
            };
            return View();
        }
    }
}