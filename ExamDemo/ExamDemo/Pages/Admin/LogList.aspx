<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LogList.aspx.cs" Inherits="ExamDemo.Pages.Admin.LogList" Title="日志管理" MasterPageFile="~/Pages/Admin/Admin.Master" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-page-head">
        <div class="admin-table-head">
            <h1 class="admin-page-title">日志管理</h1>
            <a class="btn btn-outline-secondary btn-sm" href="<%= ResolveUrl("~/Home/Index") %>">返回首页</a>
        </div>
        <p class="admin-page-desc">查询系统注册、登录及管理操作日志</p>
    </div>

    <div class="admin-filter">
        <div class="row g-3">
            <div class="col-md-3">
                <label class="form-label" for="<%= txtStartTime.ClientID %>">开始日期</label>
                <asp:TextBox ID="txtStartTime" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="col-md-3">
                <label class="form-label" for="<%= txtEndTime.ClientID %>">结束日期</label>
                <asp:TextBox ID="txtEndTime" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="col-md-3">
                <label class="form-label" for="<%= txtUserName.ClientID %>">用户名</label>
                <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" MaxLength="50" placeholder="模糊匹配" />
            </div>
            <div class="col-md-3">
                <label class="form-label" for="<%= ddlOperationType.ClientID %>">操作类型</label>
                <asp:DropDownList ID="ddlOperationType" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-3">
                <label class="form-label" for="<%= ddlResult.ClientID %>">操作结果</label>
                <asp:DropDownList ID="ddlResult" runat="server" CssClass="form-select" />
            </div>
            <div class="col-md-3">
                <label class="form-label" for="<%= txtClientIp.ClientID %>">客户端 IP</label>
                <asp:TextBox ID="txtClientIp" runat="server" CssClass="form-control" MaxLength="50" placeholder="模糊匹配" />
            </div>
            <div class="col-md-3">
                <label class="form-label" for="<%= txtKeyword.ClientID %>">日志内容关键字</label>
                <asp:TextBox ID="txtKeyword" runat="server" CssClass="form-control" MaxLength="100" placeholder="模糊匹配" />
            </div>
            <div class="col-md-3">
                <label class="form-label" for="<%= ddlPageSize.ClientID %>">每页条数</label>
                <asp:DropDownList ID="ddlPageSize" runat="server" CssClass="form-select" />
            </div>
        </div>
        <div class="admin-filter-actions">
            <asp:Button ID="btnSearch" runat="server" Text="查询" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            <asp:Button ID="btnReset" runat="server" Text="重置" CssClass="btn btn-outline-secondary" OnClick="btnReset_Click" CausesValidation="false" />
        </div>
    </div>

    <asp:Label ID="lblMessage" runat="server" CssClass="admin-message" />

    <div class="admin-table-head">
        <asp:Label ID="lblTotal" runat="server" CssClass="text-muted" />
    </div>

    <asp:GridView ID="gvLogs" runat="server" AutoGenerateColumns="false"
        CssClass="table table-bordered table-hover align-middle admin-table"
        EmptyDataText="暂无符合条件的日志"
        OnRowCommand="gvLogs_RowCommand">
        <Columns>
            <asp:BoundField DataField="Id" HeaderText="ID" ItemStyle-Width="70px" />
            <asp:BoundField DataField="CreateTime" HeaderText="操作时间" DataFormatString="{0:yyyy-MM-dd HH:mm:ss}" ItemStyle-Width="170px" />
            <asp:BoundField DataField="UserName" HeaderText="用户名" ItemStyle-Width="110px" />
            <asp:BoundField DataField="OperationTypeName" HeaderText="操作类型" ItemStyle-Width="110px" />
            <asp:TemplateField HeaderText="结果" ItemStyle-Width="70px">
                <ItemTemplate>
                    <asp:Label ID="lblResult" runat="server" Text='<%#: Eval("Result") %>'
                        CssClass='<%# Convert.ToString(Eval("Result")) == "成功" ? "badge text-bg-success" : "badge text-bg-danger" %>' />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="ClientIp" HeaderText="客户端 IP" ItemStyle-Width="130px" />
            <asp:BoundField DataField="RequestUrl" HeaderText="请求地址" />
            <asp:TemplateField HeaderText="日志内容">
                <ItemTemplate>
                    <asp:Label ID="lblContent" runat="server" Text='<%#: Truncate(Eval("LogContent"), 40) %>'
                        ToolTip='<%# Eval("LogContent") %>' />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="操作" ItemStyle-Width="80px" ItemStyle-CssClass="text-center">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkDetail" runat="server" CssClass="btn btn-sm btn-outline-primary"
                        CommandName="ViewDetail" CommandArgument='<%# Eval("Id") %>'>查看</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <div class="admin-pager">
        <asp:LinkButton ID="lnkFirstPage" runat="server" CssClass="page-btn" OnCommand="Pager_Command"
            CommandName="Pager" CommandArgument="First" Text="首页" />
        <asp:LinkButton ID="lnkPrevPage" runat="server" CssClass="page-btn" OnCommand="Pager_Command"
            CommandName="Pager" CommandArgument="Prev" Text="上一页" />
        <!--页码-->
        <asp:Repeater ID="rptPager" runat="server" OnItemCommand="rptPager_ItemCommand">
            <ItemTemplate>
                <asp:LinkButton ID="lnkPage" runat="server" CommandName="Pager"
                    CommandArgument='<%# Container.DataItem %>'
                    Text='<%# Container.DataItem %>'
                    CssClass='<%# Convert.ToInt32(Container.DataItem) == CurrentPageIndex ? "page-btn active" : "page-btn" %>' />
            </ItemTemplate>
        </asp:Repeater>
        <asp:LinkButton ID="lnkNextPage" runat="server" CssClass="page-btn" OnCommand="Pager_Command"
            CommandName="Pager" CommandArgument="Next" Text="下一页" />
        <asp:LinkButton ID="lnkLastPage" runat="server" CssClass="page-btn" OnCommand="Pager_Command"
            CommandName="Pager" CommandArgument="Last" Text="末页" />
        <asp:Label ID="lblPageInfo" runat="server" CssClass="page-info" />
    </div>
</asp:Content>
