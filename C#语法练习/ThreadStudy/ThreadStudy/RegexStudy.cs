using System.Diagnostics;
using System.Reflection.Metadata;
using System.Text.RegularExpressions;

namespace ThreadStudy
{
    public class RegexStudy
    {

        static void Main(string[] args)
        {
            Stopwatch sw = Stopwatch.StartNew();
            string s = "aaaaaaaaaaaaaaaaaaaa";
            bool ok = Regex.IsMatch(s + "X", @"^(a+)+$");
            sw.Stop();
            Console.WriteLine($"{ok}, {sw.ElapsedMilliseconds}ms");

        }
        static void Main4()
        {
            string html = @"
                <div class='item'>耳机 ¥1,299.00 138-1234-5678 2026-12-11</div>
                <div class='item'>键盘 ¥599.00 139-9876-5432 2026-12-10</div>
                <div class='item'>鼠标 ¥129.50 137-0000-1111 2026-12-09</div>";

            ////抓商品名字
            ////[^\s]= 不是空白的任意一个字符
            //foreach (Match m in Regex.Matches(html,@"<div class='item'>(?<name>[^\s]+)\s"))
            //{
            //    Console.WriteLine(m.Groups["name"].Value);
            //}

            //// ===== 第一步:抓价格 =====
            //// Matches(复数)= 抓全部;Match(单数)= 只抓第一个
            //// ¥ 放在括号外,所以 Groups["price"] 拿到的是纯数字,不带符号
            //foreach (Match m in Regex.Matches(html, @"[¥￥](?<price>\d{1,3}(,\d{3})*\.\d{2})"))
            //{
            //    Console.WriteLine(m.Groups["price"].Value);
            //}

            //Console.WriteLine("-----");

            //// ===== 第二步:抓手机号 =====
            //foreach (Match m in Regex.Matches(html, @"(?<phone>1[3-9]\d-\d{4}-\d{4})"))
            //{
            //    Console.WriteLine(m.Groups["phone"].Value);
            //}

            ////===== 第三步：抓取日期 =====
            ////
            //foreach(Match m in Regex.Matches(html, @"(?<date>20[2-9][0-9]-[0-9][0-9]-[0-9][0-9])"))
            //{
            //    Console.WriteLine(m.Groups["date"].Value);
            //}

            //按<div>切分成N块，每块是一条商品
            foreach (Match block in Regex.Matches(html,@"<div class='item'>(?<row>.+?)</div>"))
            {
                Console.WriteLine($"【{block.Groups["row"].Value}】");
                string row = block.Groups["row"].Value;
                //string name = Regex.Match(html, @"<div class='item'>(?<name>[^\s]+)\s").Groups["name"].Value;
                string name = Regex.Match(row, @"^\s*(?<name>\S+)").Groups["name"].Value;
                string price = Regex.Match(row, @"[¥￥](?<price>\d{1,3}(,\d{3})*\.\d{2})").Groups["price"].Value;
                string phone = Regex.Match(row, @"(?<phone>1[3-9]\d-\d{4}-\d{4})").Groups["phone"].Value;
                string date = Regex.Match(row, @"(?<date>20[2-9][0-9]-[0-9][0-9]-[0-9][0-9])").Groups["date"].Value;

                Console.WriteLine($"{name} | {price} | {phone} | {date}");
            }
        }

        static void Main3()
        {
            string[] lines = { "价格1,299.50元", "价格88.00元", "价格12,345,678.90元" };
            //foreach(string line in lines)
            //{
            //    Match m = Regex.Match(line, @"\d{1,3}(,\d{3})*\.\d{2}");
            //    Console.WriteLine(m.Value);
            //    Console.WriteLine($"整体={m.Groups[0].Value},组1={m.Groups[1].Value}");
            //    Console.WriteLine("==========================");
            //}

            Match m = Regex.Match("12,345,678.90", @"\d{1,3}(,\d{3})*\.\d{2}");

            Console.WriteLine(m.Groups[1].Value);          // 只留最后一次
            foreach (Capture c in m.Groups[1].Captures)    // 拿到全部
                Console.WriteLine(c.Value);

            double price = double.Parse("1,2999.50".Replace(",", ""));
            Console.WriteLine(price);              // 观察默认输出
            Console.WriteLine(price.ToString("F2")); // 观察格式化输出


        }

        static void Main2()
        {
            string[] lines = { "价格199@00元", "总价88元", "售价1,299.50元", "折扣 0.75 折" ,"中国12.@123"};
            //foreach(string line in lines)
            //{
            //    if (Regex.IsMatch(line, @"\d+\.\@\d{2}"))
            //    {
            //        Console.WriteLine(line);
            //    }
            //    if (Regex.IsMatch(line, @"\d{3}.\d{2}"))
            //    {
            //        Console.WriteLine(line);
            //    }
            //    if (Regex.IsMatch(line, @"."))
            //    {
            //        Console.WriteLine(line);
            //    }
            //}
            Console.WriteLine(Regex.IsMatch("价格199@00元", @"@{5}"));
            Console.WriteLine(Regex.IsMatch("1,299.50", @"[0-9,]\.\d{2}"));
            Console.WriteLine(Regex.Match("1,299.50", @"[0-9,]{4,5}\.\d{2}").Value);
            Console.WriteLine(Regex.Match("1,299.50", @"[0-9,]+\.\d{2}").Value);
            Console.WriteLine(Regex.Match("1,,,,299.50", @"[0-9,]{4,5}\.\d{2}").Value);
        }
        static void Main1()
        {
            Console.WriteLine("Hello");
            string[] items = { "123","订单12a345", "订单99", "订单12a34567", "无编号" };
            //foreach (string s in items)
            //{
            // \d{3}:要连续匹配到3个数字，不连续的不行
            //    if (Regex.IsMatch(s, @"\d") || Regex.IsMatch(s,@"\d+") || Regex.IsMatch(s,@"\d*")
            //            || Regex.IsMatch(s,@"\d{3}") || Regex.IsMatch(s,@"\d{2,4}"))
            //    {
            //        Console.WriteLine(s);
            //    }

            //}
            foreach (string s in items)
            {
                if (Regex.IsMatch(s, @"\d{2,4}"))
                {
                    Console.WriteLine(s);
                }
            }
        }
    }
}
