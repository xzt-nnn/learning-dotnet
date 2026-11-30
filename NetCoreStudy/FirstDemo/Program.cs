//Console.WriteLine("Hello, World!");

//Console.Write("请输入你的名字：");
//string name = Console.ReadLine();
//Console.WriteLine($"你好，{name}！");

//Console.WriteLine("请输入你的年龄");
//string input = Console.ReadLine();
//int age = int.Parse(input);
//if (age >= 18)
//{
//    Console.WriteLine("你已经成年了");
//}
//else
//{
//    Console.WriteLine("你还为成年");
//}
//Console.WriteLine($"年龄:{input}");

//Console.WriteLine("求和,输入数字n:");
////int n = int.Parse(Console.ReadLine());
//string input = Console.ReadLine();
//int n = int.Parse(input);
//int ret = 0;
//for(int i = 0;i<= n; i++)
//{
//    ret += i;
//}
//Console.WriteLine(ret);

//using FirstDemo.Models;

//List<Book> list = new List<Book>()
//{
//    new Book("111","222",10.11),
//    new Book("111","222",10.11),
//    new Book("111","222",10.11)
//};

//foreach(Book book in list)
//{
//    book.ShowBook(book);
//}

//try
//{
//    // 有可能出错的代码，放这里
//    string input = Console.ReadLine();
//    int num = int.Parse(input);
//    Console.WriteLine($"你输入的数字是：{num}");
//}
//catch
//{
//    // 如果 try 里面代码报错了，就跳到这里执行
//    Console.WriteLine("输入格式不对，不是合法数字！");
//}

//using FirstDemo.Enums;

//string str = "Hello DotNet";

//// 长度
//Console.WriteLine(str.Length);

//// 转大写、转小写
//Console.WriteLine(str.ToUpper());
//Console.WriteLine(str.ToLower());

//// 判断是否包含指定内容，返回 bool
//Console.WriteLine(str.Contains("Dot"));

//// 判断开头、结尾
//Console.WriteLine(str.StartsWith("Hello"));
//Console.WriteLine(str.EndsWith("Net"));

//// 查找下标，找不到返回 -1
//int index = str.IndexOf("Dot");
//Console.WriteLine(index);

//// 截取字符串：从下标index开始，取后面一段
//string sub = str.Substring(index);
//Console.WriteLine(sub);

//// 替换
//string newStr = str.Replace("DotNet", "C#");
//Console.WriteLine(newStr);

//// 去掉首尾空格（输入场景高频）
//string input = "   测试文字   ";
//string trimStr = input.Trim();
//Console.WriteLine(trimStr);


//string data = "90,85,77,96";
//string[] arr = data.Split(',');
//foreach (var item in arr)
//{
//    Console.WriteLine(item);
//}


//string a = "张三";
//string b = "20岁";

//// 方式1：+ 简单拼接
//string res1 = a + "，" + b;

//// 方式2：插值 $"" （我们前面一直在用，优先推荐）
//string res2 = $"{a}，{b}";

//// 方式3：string.Format（老项目多见）
//string res3 = string.Format("{0}，{1}", a, b);


//string s1 = "";    // 空字符串，有对象，长度0
//string s2 = null;  // null，没有实例，调用s2.Length会直接报错

//// 推荐：判断是否为空或者null
//if (string.IsNullOrEmpty(s1))
//{
//    Console.WriteLine("是空或者null");
//}
//// 判断是否空白（空格、制表符也算空）
//if (string.IsNullOrWhiteSpace("   "))
//{
//    Console.WriteLine("只有空白字符");
//}


// 枚举转int
//using FirstDemo.Enums;
//using FirstDemo.Models;

//OrderStatus status = OrderStatus.Paid;
//int num = (int)status;
//Console.WriteLine(num); // 输出2

//// int转枚举
//int n = 3;
//OrderStatus s = (OrderStatus)n;
//Console.WriteLine(s); // 输出Shipped

//Calc c = new Calc();
//int ret = c.Add(1, 1);
//Console.WriteLine(ret);

//Dog dog = new Dog();
//dog.Name = "旺财";
//dog.Eat();

// ========== 顶级执行代码（放最上面） ==========
//CalcDelegate func = Add;
//int ret = func(1, 1);
//Console.WriteLine(ret);

//func = Sub;
//int ret2 = func(5, 2);
//Console.WriteLine(ret2);

//// ========== 局部函数放在顶级语句中，委托类型放到文件末尾 ==========
//int Add(int a, int b) => a + b;
//int Sub(int a, int b) => a - b;

//public delegate int CalcDelegate(int a, int b);


using FirstDemo.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 注册EF Core上下文
builder.Services.AddDbContext<CoreTestDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConn"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

