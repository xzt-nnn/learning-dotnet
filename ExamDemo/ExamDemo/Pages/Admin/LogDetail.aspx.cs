// 文件路径：/Pages/Admin/LogDetail.aspx.cs
using System;
using System.Web.Mvc;
using System.Web.UI;
using ExamDemo.Models.DTO;
using ExamDemo.Services;

namespace ExamDemo.Pages.Admin
{
    /// <summary>日志详情页：按地址栏 id 加载单条日志</summary>
    public partial class LogDetail : AdminPageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadLog();
            }
        }

        private void LoadLog()
        {
            long logId;
            Request.Headers;
            Request.QueryString;
            Request.Form;
            if (!long.TryParse(Request["id"], out logId))
            {
                ShowNotFound();
                return;
            }

            ILogService logService = DependencyResolver.Current.GetService<ILogService>();
            LogDetailVO log = logService == null ? null : logService.GetLog(logId);
            if (log == null)
            {
                ShowNotFound();
                return;
            }

            litId.Text = log.Id.ToString();
            litCreateTime.Text = log.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
            litUserName.Text = string.IsNullOrWhiteSpace(log.UserName) ? "-" : log.UserName;
            litUserId.Text = log.UserId.HasValue ? log.UserId.Value.ToString() : "-";
            litOperationType.Text = log.OperationTypeName;
            litResult.Text = log.Result;
            litClientIp.Text = log.ClientIp;
            litRequestUrl.Text = log.RequestUrl;
            litLogContent.Text = log.LogContent;

            pnlDetail.Visible = true;
            pnlNotFound.Visible = false;
        }

        private void ShowNotFound()
        {
            pnlDetail.Visible = false;
            pnlNotFound.Visible = true;
        }
    }
}
