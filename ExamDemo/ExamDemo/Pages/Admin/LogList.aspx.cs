// 文件路径：/Pages/Admin/LogList.aspx.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using ExamDemo.Models.Common;
using ExamDemo.Models.DTO;
using ExamDemo.Services;

namespace ExamDemo.Pages.Admin
{
    /// <summary>日志管理列表页：服务端控件回发完成筛选、分页与查看</summary>
    public partial class LogList : AdminPageBase
    {
        private const int DefaultPageSize = 20;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                InitFilters();
                BindLogs();
            }
        }

        /// <summary>查询按钮</summary>
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            ViewState["LogPageIndex"] = 1;
            BindLogs();
        }

        /// <summary>重置筛选条件</summary>
        protected void btnReset_Click(object sender, EventArgs e)
        {
            InitFilters();
            ViewState["LogPageIndex"] = 1;
            BindLogs();
        }

        /// <summary>当前页码，从 1 开始，保存在 ViewState 中</summary>
        protected int CurrentPageIndex
        {
            get
            {
                object stored = ViewState["LogPageIndex"];
                int pageIndex;
                if (stored != null && int.TryParse(stored.ToString(), out pageIndex) && pageIndex > 0)
                {
                    return pageIndex;
                }
                return 1;
            }
        }

        /// <summary>分页条：首页 / 上一页 / 下一页 / 末页</summary>
        protected void Pager_Command(object sender, CommandEventArgs e)
        {
            NavigateToPage(Convert.ToString(e.CommandArgument));
        }

        /// <summary>分页条：页码按钮</summary>
        protected void rptPager_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            NavigateToPage(Convert.ToString(e.CommandArgument));
        }

        private void NavigateToPage(string commandArgument)
        {
            var dic = new Dictionary<int, string>
            {
                [1] = "a"
            };
            dic.Add(1, "b");
            dic[1] = "c";
            List
                HashSet;
            dic.ToList();
            if (!int.TryParse(Convert.ToString(ViewState["LogTotalPages"]), out var totalPages) || totalPages <= 0)
            {
                return;
            }

            int currentPage = CurrentPageIndex;
            int targetPage = currentPage;

            switch (commandArgument)
            {
                case "First":
                    targetPage = 1;
                    break;
                case "Prev":
                    targetPage = currentPage - 1;
                    break;
                case "Next":
                    targetPage = currentPage + 1;
                    break;
                case "Last":
                    targetPage = totalPages;
                    break;
                default:
                    int pageNumber;
                    if (!int.TryParse(commandArgument, out pageNumber))
                    {
                        return;
                    }
                    targetPage = pageNumber;
                    break;
            }

            if (targetPage < 1)
            {
                targetPage = 1;
            }
            if (targetPage > totalPages)
            {
                targetPage = totalPages;
            }
            if (targetPage == currentPage)
            {
                return;
            }

            ViewState["LogPageIndex"] = targetPage;
            BindLogs();
        }

        /// <summary>绑定分页条按钮与页码窗口</summary>
        private void BindPager(PagedResult<LogListItemVO> result)
        {
            ViewState["LogTotalPages"] = result.TotalPages;

            rptPager.DataSource = BuildPageNumbers(result.PageIndex, result.TotalPages);
            rptPager.DataBind();

            //置分页按钮可用状态，不可用时置灰
            SetPagerButtonState(lnkFirstPage, result.PageIndex > 1);
            SetPagerButtonState(lnkPrevPage, result.PageIndex > 1);
            SetPagerButtonState(lnkNextPage, result.PageIndex < result.TotalPages);
            SetPagerButtonState(lnkLastPage, result.PageIndex < result.TotalPages);

            lblPageInfo.Text = result.TotalPages == 0
                ? "暂无数据"
                : string.Format("第 {0} / {1} 页", result.PageIndex, result.TotalPages);
        }

        /// <summary>生成以当前页为中心的页码窗口，最多 5 个</summary>
        private IList<int> BuildPageNumbers(int currentPage, int totalPages)
        {
            List<int> pages = new List<int>();
            const int windowSize = 5;

            int start = Math.Max(1, currentPage - windowSize / 2);
            int end = Math.Min(totalPages, start + windowSize - 1);
            start = Math.Max(1, end - windowSize + 1);

            for (int page = start; page <= end; page++)
            {
                pages.Add(page);
            }
            return pages;
        }

        /// <summary>设置分页按钮可用状态，不可用时置灰</summary>
        private void SetPagerButtonState(LinkButton button, bool enabled)
        {
            button.Enabled = enabled;
            button.CssClass = enabled ? "page-btn" : "page-btn disabled";
        }

        /// <summary>行命令：查看详情</summary>
        protected void gvLogs_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ViewDetail")
            {
                return;
            }

            long logId;
            if (!long.TryParse(Convert.ToString(e.CommandArgument), out logId))
            {
                return;
            }

            Response.Redirect("LogDetail.aspx?id=" + logId, true);
        }

        /// <summary>初始化筛选控件</summary>
        private void InitFilters()
        {
            txtStartTime.Text = DateTime.Today.AddDays(-6).ToString("yyyy-MM-dd");
            txtEndTime.Text = DateTime.Today.ToString("yyyy-MM-dd");//页面上是TextMode="Date"，浏览器此时只认yyyy-MM-dd
            txtUserName.Text = string.Empty;
            txtClientIp.Text = string.Empty;
            txtKeyword.Text = string.Empty;

            ddlOperationType.Items.Clear();
            ddlOperationType.Items.Add(new ListItem("全部类型", string.Empty));
            //将
            foreach (OperationTypeEnum type in Enum.GetValues(typeof(OperationTypeEnum)))
            {
                ddlOperationType.Items.Add(new ListItem(
                    //数字转中文
                    OperationTypeHelper.GetName((int)type)
                    , ((int)type).ToString()));
            }

            ddlResult.Items.Clear();
            ddlResult.Items.Add(new ListItem("全部结果", string.Empty));
            //new ListItem(Text,Value);
            //Text：页面上展示给人看的文字，Value：提交到后台的实际值
            ddlResult.Items.Add(new ListItem("成功", "成功"));
            ddlResult.Items.Add(new ListItem("失败", "失败"));

            ddlPageSize.Items.Clear();
            ddlPageSize.Items.Add(new ListItem("20 条/页", "20"));
            ddlPageSize.Items.Add(new ListItem("50 条/页", "50"));
            ddlPageSize.Items.Add(new ListItem("100 条/页", "100"));
        }

        /// <summary>按当前控件条件查询并绑定列表</summary>
        private void BindLogs()
        {
            lblMessage.Text = string.Empty;
            lblMessage.CssClass = "admin-message";

            LogQuery query;
            string errorMessage;
            //拼接查询对象
            if (!TryBuildQuery(out query, out errorMessage))
            {
                lblMessage.Text = errorMessage;
                lblMessage.CssClass = "admin-message text-danger";
                return;
            }

            ILogService logService = DependencyResolver.Current.GetService<ILogService>();
            if (logService == null)
            {
                lblMessage.Text = "日志服务不可用，请稍后重试";
                lblMessage.CssClass = "admin-message text-danger";
                return;
            }

            try
            {
                //分页查询的结果
                PagedResult<LogListItemVO> result = logService.QueryLogs(query);

                ViewState["LogPageIndex"] = result.PageIndex;
                gvLogs.DataSource = result.Items;
                //绑定日志列表数据
                gvLogs.DataBind();
                //绑定分页时的一些页码
                BindPager(result);

                lblTotal.Text = string.Format("共 {0} 条记录，第 {1}/{2} 页",
                    result.TotalCount,
                    result.TotalPages == 0 ? 0 : result.PageIndex,
                    result.TotalPages);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("[LogList] 查询日志失败：" + ex);
                lblMessage.Text = "查询失败，请稍后重试";
                lblMessage.CssClass = "admin-message text-danger";
            }
        }

        /// <summary>把控件值转换为查询条件，日期非法或区间颠倒时返回 false</summary>
        private bool TryBuildQuery(out LogQuery query, out string errorMessage)
        {
            query = new LogQuery
            {
                PageIndex = CurrentPageIndex,
                //取每页条数，非法值回退默认 20
                PageSize = ParsePageSize()
            };
            errorMessage = string.Empty;

            DateTime startTime;
            if (!string.IsNullOrWhiteSpace(txtStartTime.Text))
            {
                if (!DateTime.TryParse(txtStartTime.Text, out startTime))
                {
                    errorMessage = "开始日期格式不正确";
                    return false;
                }
                query.StartTime = startTime.Date;
            }

            DateTime endTime;
            if (!string.IsNullOrWhiteSpace(txtEndTime.Text))
            {
                if (!DateTime.TryParse(txtEndTime.Text, out endTime))
                {
                    errorMessage = "结束日期格式不正确";
                    return false;
                }
                query.EndTime = endTime.Date;
            }

            if (query.StartTime.HasValue && query.EndTime.HasValue &&
                query.StartTime.Value > query.EndTime.Value)
            {
                errorMessage = "开始日期不能晚于结束日期";
                return false;
            }

            query.UserName = txtUserName.Text.Trim();
            query.ClientIp = txtClientIp.Text.Trim();
            query.Keyword = txtKeyword.Text.Trim();
            //操作结果
            query.Result = ddlResult.SelectedValue;

            //尝试将操作类型字符串转为数字
            int operationType;
            if (int.TryParse(ddlOperationType.SelectedValue, out operationType))
            {
                query.OperationType = operationType;
            }

            return true;
        }

        /// <summary>取每页条数，非法值回退默认 20</summary>
        private int ParsePageSize()
        {
            int pageSize;
            if (int.TryParse(ddlPageSize.SelectedValue, out pageSize))
            {
                return pageSize;
            }
            return DefaultPageSize;
        }

        /// <summary>列表内容截断展示，完整内容通过 ToolTip 查看</summary>
        protected string Truncate(object value, int maxLength)
        {
            string text = Convert.ToString(value);
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            return text.Length <= maxLength ? text : text.Substring(0, maxLength) + "...";
        }
    }
}
