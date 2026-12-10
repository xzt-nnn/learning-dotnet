using System.Text.RegularExpressions;

namespace ThreadStudy
{
    public class RegexStudy
    {
        static void Main()
        {
            string[] lines = { "价格199.00元", "总价88元", "售价1,299.50元", "折扣 0.75 折" ,"中国12@123"};
            foreach(string line in lines)
            {
                if (Regex.IsMatch(line, @"\d+\.\d{2}"))
                {
                    Console.WriteLine(line);
                }
            }
            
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
