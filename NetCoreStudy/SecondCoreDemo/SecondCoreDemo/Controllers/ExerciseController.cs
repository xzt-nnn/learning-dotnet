using Microsoft.AspNetCore.Mvc;
using SecondCoreDemo.Filters;
using SecondCoreDemo.Models;
using SecondCoreDemo.Services;

namespace SecondCoreDemo.Controllers
{
    public class ExerciseController : Controller
    {

        private readonly IStudentService _studentService;

        public ExerciseController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public IActionResult Index()
        {
            //ViewBag.MessageMMM = "Hello World!";
            //ViewData["Name"] = "徐子童";

            //StudentViewModel stu = new StudentViewModel()
            //{
            //    Id = 1,
            //    StudentName = "徐子童",
            //    Age = 22,
            //    Major = "计算机科学与技术"
            //};


            //var stuList = new List<StudentViewModel>()
            //{
            //    new StudentViewModel{ Id = 1, StudentName = "徐子童", Age = 22, Major = "计算机" },
            //    new StudentViewModel{ Id = 2, StudentName = "张三", Age = 21, Major = "软件工程" },
            //    new StudentViewModel{ Id = 3, StudentName = "李四", Age = 23, Major = "网络工程" }
            //};

            var stuList = _studentService.GetAll();


            return View(stuList);
        }

        public IActionResult Detail(int id)
        {
            //var stuList = new List<StudentViewModel>()
            //{
            //    new StudentViewModel{ Id = 1, StudentName = "徐子童", Age = 22, Major = "计算机" },
            //    new StudentViewModel{ Id = 2, StudentName = "张三", Age = 21, Major = "软件工程" },
            //    new StudentViewModel{ Id = 3, StudentName = "李四", Age = 23, Major = "网络工程" }
            //};

            //var stu = stuList.FirstOrDefault(s => s.Id == id);
            //if (stu == null)
            //{
            //    return NotFound();
            //}
            var stu = _studentService.GetById(id);
            return View(stu);
        }

        public IActionResult Test([FromServices] ITestService s1, [FromServices] ITestService s2)
        {
            s1.Num++;
            s2.Num+=2;
            return Content($"s1={s1.Num}, s2={s2.Num}");
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(StudentViewModel student)
        {
            if (ModelState.IsValid)
            {
                _studentService.Add(student);
                return RedirectToAction("Index");

            }
            else
            {
                return View(student);
            }
        }

        // ========== 编辑 ==========
        // GET：打开编辑页面，回显原有数据
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var stu = _studentService.GetById(id);
            if (stu == null)
            {
                return NotFound();
            }
            return View(stu);
        }

        // POST：提交编辑表单
        [HttpPost]
        public IActionResult Edit(StudentViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = _studentService.Update(model);
                if (result)
                {
                    // 修改成功，重定向列表
                    return RedirectToAction("Index");
                }
            }
            // 失败，返回表单，保留错误和填写内容
            return View(model);
        }

        // ========== 删除 ==========
        // 这里先用GET做演示；企业正式项目删除推荐用HttpPost/HttpDelete，防止爬虫误删
        public IActionResult Delete(int id)
        {
            _studentService.Delete(id);
            return RedirectToAction("Index");
        }

    }
}
