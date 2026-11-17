<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UploadImageControl.ascx.cs" Inherits="WebFormsUploadDemo.UploadImageControl" %>

<%-- 上传控件 + 提交按钮 --%>
<asp:FileUpload ID="fuImage" runat="server" />
<asp:Button ID="btnUpload" runat="server" Text="上传图片" OnClick="btnUpload_Click" />
<br />
<asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
