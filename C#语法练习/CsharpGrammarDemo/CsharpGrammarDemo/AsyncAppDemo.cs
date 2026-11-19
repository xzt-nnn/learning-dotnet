using System;
using System.Collections.Generic;
using System.Text;

namespace CsharpGrammarDemo
{
    internal class AsyncAppDemo
    {

        static async Task Main(string[] args)
        {
            //创建信号源
            using var cts = new CancellationTokenSource();
            var token = cts.Token;

            //3秒后自动发取消信号
            cts.CancelAfter(3000);
            Console.WriteLine("启动任务，3秒后自动取消");

            try
            {
                var result = await RunLongTaskAsync(token);
                Console.WriteLine("任务正常完成");
            }
            catch(Exception e)
            {
                Console.WriteLine("任务执行超时");
            }
        }

        static async Task<int> RunLongTaskAsync(CancellationToken token)
        {
            for (int i = 1; i <= 10; i++)
            {
                // 检测是否收到取消信号，收到直接抛取消异常
                token.ThrowIfCancellationRequested();

                Console.WriteLine($"正在执行第{i}步");
                await Task.Delay(500, token);
            }
            return 999;
        }

        static async Task Main3(string[] args)
        {
            Task<int> t1 = TaskOneAsync();
            Task<int> t2 = TaskTwoAsync();

            Console.WriteLine("两个任务已启动");

            Task<int> finishedTask = await Task.WhenAny(t1, t2);

            int result = await finishedTask;

            Console.WriteLine($"最先完成的任务结果是：{result}");
            Thread.Sleep(3000);
        }

        static async Task<int> TaskOneAsync()
        {
            await Task.Delay(1000);
            Console.WriteLine("任务1执行完毕");
            return 100;
        }

        static async Task<int> TaskTwoAsync()
        {
            await Task.Delay(3000);
            Console.WriteLine("任务2执行完毕");
            return 200;
        }
        static async Task Main2(string[] args)
        {
            Console.WriteLine("准备启动异步任务");
            Task t = TestExceptionAsync();
            Console.WriteLine("异步任务正常跑完，没有异常");
            try
            {
                await t;
            }catch(Exception e)
            {
                throw new Exception($"捕获到异常：{e.Message}");
            }
            //Console.ReadKey();
        }

        static async Task TestExceptionAsync()
        {
            Console.WriteLine("异步任务开始");
            await Task.Delay(1500);
            // 主动抛出异常，模拟报错（比如数据库查询失败、接口调用失败）
            throw new Exception("这里出问题啦！");
        }

        //static void Main(string[] args)
        //{
        //    Console.WriteLine($"开始，时间：{DateTime.Now:HH:mm:ss}");
        //    RunTwoTask().Wait();
        //    //Thread.Sleep(3000);
        //    Console.WriteLine($"全部完成，时间：{DateTime.Now:HH:mm:ss}");
        //    Console.ReadKey();
        //}

        //static async Task RunTwoTask()
        //{
        //    // 重点：这里只是启动任务，没有await！任务已经开始计时
        //    Task t1 = WorkA();
        //    Task t2 = WorkB();

        //    // 等待两个任务全部完成
        //    await Task.WhenAll(t1, t2);
        //}

        //static async Task WorkA()
        //{
        //    Console.WriteLine($"WorkA 开始 {DateTime.Now:HH:mm:ss}");
        //    await Task.Delay(3000);
        //    Console.WriteLine($"WorkA 结束 {DateTime.Now:HH:mm:ss}");
        //}

        //static async Task WorkB()
        //{
        //    Console.WriteLine($"WorkB 开始 {DateTime.Now:HH:mm:ss}");
        //    await Task.Delay(3000);
        //    Console.WriteLine($"WorkB 结束 {DateTime.Now:HH:mm:ss}");
        //}

        static async Task Main1(string[] args)
        {
            Console.WriteLine($"【主线程】ID:{Thread.CurrentThread.ManagedThreadId}");

            // 启动异步任务
            Task asyncTask = DoWorkAsync();

            // 等待异步任务收尾
            //asyncTask.Wait();

            // 主线程循环，持续干别的事情
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"【主线程在忙别的】第{i}次输出，线程ID:{Thread.CurrentThread.ManagedThreadId}");
                Thread.Sleep(1000);
            }

            // 等待异步任务收尾
            await asyncTask;
            Console.WriteLine("全部结束");
        }

        static async Task DoWorkAsync()
        {
            Console.WriteLine($"【异步任务开始】线程ID:{Thread.CurrentThread.ManagedThreadId}");
            Console.WriteLine("==== 马上进入 await Task.Delay(3000)，线程释放 ====");

            // 这里等待3秒，此时这个线程会归还线程池！
            await Task.Delay(20000);

            // await完成之后，会从线程池拿一个线程继续往下跑（不一定是刚才那个线程！）
            Console.WriteLine($"【异步任务唤醒继续执行】线程ID:{Thread.CurrentThread.ManagedThreadId}");
            Console.WriteLine("异步任务完成");
        }

        //static void Main(string[] args)
        //{
        //    Console.WriteLine("程序启动");
        //    DoWorkAsync().Wait();
        //    Console.WriteLine("程序结束");
        //    Console.ReadKey();
        //}

        //private static async Task DoWorkAsync()
        //{
        //    Console.WriteLine("异步：开始干活");
        //    await Task.Delay(3000);
        //    Console.WriteLine("异步：活干完了");
        //}

        //static void Main(string[] args)
        //{
        //    Console.WriteLine($"开始，时间：{DateTime.Now:HH:mm:ss}");
        //    RunTwoTask().Wait();
        //    Console.WriteLine($"全部完成，时间：{DateTime.Now:HH:mm:ss}");
        //    Console.ReadKey();
        //}

        //static async Task RunTwoTask()
        //{
        //    // 先启动任务，不要立刻await！任务启动后就开始跑了
        //    Task t1 = WorkA();
        //    Task t2 = WorkB();

        //    // 两个任务已经同时在跑，这里等待全部完成
        //    await Task.WhenAll(t1, t2);
        //}

        //static async Task WorkA()
        //{
        //    Console.WriteLine($"WorkA 开始 {DateTime.Now:HH:mm:ss}");
        //    await Task.Delay(3000);
        //    Console.WriteLine($"WorkA 结束 {DateTime.Now:HH:mm:ss}");
        //}

        //static async Task WorkB()
        //{
        //    Console.WriteLine($"WorkB 开始 {DateTime.Now:HH:mm:ss}");
        //    await Task.Delay(3000);
        //    Console.WriteLine($"WorkB 结束 {DateTime.Now:HH:mm:ss}");
        //}
    }
}
