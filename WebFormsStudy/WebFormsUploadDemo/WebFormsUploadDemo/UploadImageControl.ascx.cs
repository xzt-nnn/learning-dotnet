using System;
using System.IO;

namespace WebFormsUploadDemo
{
    public partial class UploadImageControl : System.Web.UI.UserControl
    {
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            if (!fuImage.HasFile)
            {
                lblMsg.Text = "请先选择图片！";
                return;
            }

            // 拿到文件后缀
            string ext = Path.GetExtension(fuImage.FileName).ToLower();
            // 只允许图片格式
            if (ext != ".jpg" && ext != ".png" && ext != ".jpeg" && ext != ".gif")
            {
                lblMsg.Text = "只允许上传jpg/png/gif图片！";
                return;
            }

            // 虚拟目录对应的物理路径 D:\UploadImages
            string saveDir = @"D:\UploadImages";
            // 生成唯一文件名，防止重名覆盖
            string fileName = Guid.NewGuid() + ext;
            string fullSavePath = Path.Combine(saveDir, fileName);

            try
            {
                fuImage.SaveAs(fullSavePath);
                // 图片访问地址
                string imgUrl = $"/UploadImages/{fileName}";
                lblMsg.Text = $"上传成功！图片地址：<a target='_blank' href='{imgUrl}'>{imgUrl}</a>";
            }
            catch (Exception ex)
            {
                lblMsg.Text = "上传失败：" + ex.Message;
            }
        }
    }
}
