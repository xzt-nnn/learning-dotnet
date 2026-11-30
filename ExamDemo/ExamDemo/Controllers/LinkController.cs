using ExamDemo.Filters;
using ExamDemo.Infrastructure;
using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Models.Entity;
using ExamDemo.Services;
using ExamDemo.Services.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;

namespace ExamDemo.Controllers
{
    [AdminAuthorize]
    public class LinkController : Controller
    {

        private readonly ILinkService _linkService;
        private readonly ILogService _logService;

        public LinkController(ILinkService linkService, ILogService logService)
        {
            _linkService = linkService;
            _logService = logService;
        }

        [HttpGet]
        // GET: Link
        public ActionResult Index(int pageIndex=1,int pageSize=10)
        {
            ViewBag.Modules = _linkService.GetModuleOptions();
            return View(_linkService.GetPage(pageIndex,pageSize));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize(isCheck=false)]
        public ActionResult Add(LinkAddRequest request)
        {
            long userId;
            string userName;
            if (!FormsAuthHelper.TryGet(out userId, out userName))
            {
                return Json(Result.Fail(401, "登录已失效，请重新登录"));
            }

            if (!ModelState.IsValid)
            {
                var messages = ModelState.Values //拿到 MVC 模型验证里所有字段的验证状态（表单提交后，模型校验失败时存错误的地方）
                    .SelectMany(v => v.Errors) //把每一个字段对应的多条错误摊开，得到全部错误集合
                    .Select(e => e.ErrorMessage) //只取出错误文本 ErrorMessage
                    .Where(m => !string.IsNullOrWhiteSpace(m))//过滤掉空、空格、空白字符串的无效错误消息
                    .Distinct()//去重，相同的提示只保留一条
                    .ToArray();//最后转成字符串数组 string[]

                var message = messages.Length == 0 ? "参数校验失败" : string.Join("；", messages);

                //写入日志表
                _logService.Write(userId, userName, OperationTypeEnum.LinkManage,
                    Request.RawUrl, Utils.GetClientIp(), "参数校验失败：" + message, false);

                return Json(Result.Fail(400, message));
            }

            return Json(_linkService.AddLink(request, userId, userName,
                Utils.GetClientIp(), Request.RawUrl));

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult Delete(long id)
        {
            long userId;
            string userName;
            if (!FormsAuthHelper.TryGet(out userId, out userName))
            {
                return Json(Result.Fail(401, "登录已失效，请重新登录"));
            }

            return Json(_linkService.DeleteLink(id, userId, userName,
                Utils.GetClientIp(), Request.RawUrl));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult Bind(BindLinksRequest request)
        {
            long userId;
            string userName;
            if (!FormsAuthHelper.TryGet(out userId, out userName))
            {
                return Json(Result.Fail(401, "登录已失效，请重新登录"));
            }

            return Json(_linkService.BindLinks(request, userId, userName,
                Utils.GetClientIp(), Request.RawUrl));
        }

        [HttpGet]
        [AdminAuthorize]
        public ActionResult Detail(long id)
        {
            Link link = _linkService.GetById(id);
            if (link == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Modules = _linkService.GetModulesByLink(id);
            return View(link);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult Update(LinkUpdateRequest request)
        {
            long userId;
            string userName;
            if (!FormsAuthHelper.TryGet(out userId, out userName))
            {
                return Json(Result.Fail(401, "登录已失效，请重新登录"));
            }

            return Json(_linkService.UpdateLink(request, userId, userName,
                Utils.GetClientIp(), Request.RawUrl));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public ActionResult UnbindModule(long linkId, long moduleId)
        {
            long userId;
            string userName;
            if (!FormsAuthHelper.TryGet(out userId, out userName))
            {
                return Json(Result.Fail(401, "登录已失效，请重新登录"));
            }

            return Json(_linkService.UnbindModule(linkId, moduleId, userId, userName,
                Utils.GetClientIp(), Request.RawUrl));
        }
    }
}