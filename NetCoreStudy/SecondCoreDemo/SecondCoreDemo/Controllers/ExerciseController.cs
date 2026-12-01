using Microsoft.AspNetCore.Mvc;
using SecondCoreDemo.Models;

namespace SecondCoreDemo.Controllers
{
    public class ExerciseController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.MessageMMM = "Hello World!";
            ViewData["Name"] = "徐子童";

            StudentViewModel stu = new StudentViewModel()
            {
                Id = 1,
                StudentName = "徐子童",
                Age = 22,
                Major = "计算机科学与技术"
            };


            var stuList = new List<StudentViewModel>()
            {
                new StudentViewModel{ Id = 1, StudentName = "徐子童", Age = 22, Major = "计算机" },
                new StudentViewModel{ Id = 2, StudentName = "张三", Age = 21, Major = "软件工程" },
                new StudentViewModel{ Id = 3, StudentName = "李四", Age = 23, Major = "网络工程" }
            };

            return View(stuList);
        }

        public IActionResult Detail(int id)
        {
            var stuList = new List<StudentViewModel>()
            {
                new StudentViewModel{ Id = 1, StudentName = "徐子童", Age = 22, Major = "计算机" },
                new StudentViewModel{ Id = 2, StudentName = "张三", Age = 21, Major = "软件工程" },
                new StudentViewModel{ Id = 3, StudentName = "李四", Age = 23, Major = "网络工程" }
            };

            var stu = stuList.FirstOrDefault(s => s.Id == id);
            if (stu == null)
            {
                return NotFound();
            }
            return View(stu);
        }
    }
}
