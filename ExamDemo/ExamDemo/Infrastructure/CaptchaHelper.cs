// 文件路径：/Infrastructure/CaptchaHelper.cs
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Text;

namespace ExamDemo.Infrastructure
{
    /// <summary>图形验证码生成工具（注册、登录共用）</summary>
    public static class CaptchaHelper
    {
        private const string CharPool = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
        //验证码长度
        private const int CaptchaLength = 4;
        private static readonly Random Rnd = new Random();

        /// <summary>
        /// 生成 4 位验证码图片，返回 PNG 图片的 Base64 字符串（不含 data: 前缀）
        /// </summary>
        /// <param name="code">输出：验证码明文，用于写入 Redis</param>
        public static string Generate(out string code)
        {
            var builder = new StringBuilder(CaptchaLength);
            //循环从字符池中随机调字符拼成4位字符串
            for (var i = 0; i < CaptchaLength; i++)
            {
                builder.Append(CharPool[Next(0, CharPool.Length)]);
            }
            code = builder.ToString();

            const int width = 100;
            const int height = 36;

            //创建画布
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (var font = new Font("Arial", 20, FontStyle.Bold))
                {
                    for (var i = 0; i < code.Length; i++)
                    {
                        using (var brush = new SolidBrush(RandomColor(40, 150)))
                        {
                            graphics.DrawString(code[i].ToString(), font, brush,
                                6 + i * 22, 2 + Next(0, 6));
                        }
                    }
                }

                // 干扰线
                for (var i = 0; i < 5; i++)
                {
                    using (var pen = new Pen(RandomColor(120, 220), 1))
                    {
                        graphics.DrawLine(pen, Next(0, width), Next(0, height),
                            Next(0, width), Next(0, height));
                    }
                }

                // 噪点
                for (var i = 0; i < 30; i++)
                {
                    using (var brush = new SolidBrush(RandomColor(120, 220)))
                    {
                        graphics.FillEllipse(brush, Next(0, width), Next(0, height), 2, 2);
                    }
                }

                //图片转base64
                using (var stream = new MemoryStream())
                {
                    //转为字节数组
                    bitmap.Save(stream, ImageFormat.Png);
                    return Convert.ToBase64String(stream.ToArray());
                }
            }
        }

        private static int Next(int minValue, int maxValue)
        {
            //Ramdon对象内部有一串连续的状态值，加锁，防止线程覆盖的现象
            lock (Rnd)
            {
                return Rnd.Next(minValue, maxValue);
            }
        }


        private static Color RandomColor(int min, int max)
        {
            return Color.FromArgb(Next(min, max), Next(min, max), Next(min, max));
        }
    }
}