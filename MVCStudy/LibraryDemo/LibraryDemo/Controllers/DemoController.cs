using LibraryDemo.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LibraryDemo.Controllers
{
    public class DemoController : Controller
    {

        [HttpGet]
        public ActionResult Index()
        {
            return View(new DemoBindVm
            {
                Name="演示数据",Age=20,Items=new List<DemoItemVm>
                {
                    new DemoItemVm{Title="第一行",Qty=1},
                    new DemoItemVm{Title="第二行",Qty=2}
                }
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DemoBindVm vm, int[] ids,List<string> tags)
        {
            ViewBag.Ids = ids ?? new int[0];
            ViewBag.Tags = tags ?? new List<string>();
            return View(vm);
        }
    }
}