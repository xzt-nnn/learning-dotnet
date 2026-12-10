using System.Collections.Concurrent;
using System.Diagnostics;

namespace ThreadStudy
{
    internal class Program
    {

        static async Task Main(string[] args)
        {
            AsyncLocal<string> ctx = new AsyncLocal<string>();
            ctx.Value = "主流程";

            Console.WriteLine($"开始: {ctx.Value}, 线程 {Thread.CurrentThread.ManagedThreadId}");

            await Task.Run(() =>
            {
                Console.WriteLine($"子任务内: {ctx.Value}, 线程 {Thread.CurrentThread.ManagedThreadId}");
                ctx.Value = "子任务改的";     // 改的是子分支的副本
                Console.WriteLine($"子任务改后: {ctx.Value}");
            });

            Console.WriteLine($"回到主流程: {ctx.Value}, 线程 {Thread.CurrentThread.ManagedThreadId}");

        }

        static void Main20(string[] args)
        {
            ThreadLocal<int> local = new ThreadLocal<int>(() => 0);
            int counter = 0;
            Parallel.For(0, 5, i =>
            {
                local.Value = local.Value + 1;
                Interlocked.Increment(ref counter);
                Console.WriteLine(counter);
                Console.WriteLine($"线程{Thread.CurrentThread.ManagedThreadId}:local={local.Value}");
            });
        }

        static void Main19(string[] args)
        {
            long total = 0;
            Parallel.For(0, 1000,
                () => 0L,//初始化，每个线程一份局部和
                (i, state, local) => local + Math.Abs(i),//每次累加到自己的局部和中
                local => Interlocked.Add(ref total,local));//将局部分并入总和
            Console.WriteLine(total);
        }

        static void Main18(string[] args)
        {
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < 100000000; i++)
            {
                double x = Math.Sqrt(i) * Math.Sin(i);
            }
            sw.Stop();
            Console.WriteLine($"普通 for: {sw.ElapsedMilliseconds}ms");

            sw.Restart();
            Parallel.For(0, 100000000, i =>
            {
                double x = Math.Sqrt(i) * Math.Sin(i);
            });
            sw.Stop();
            Console.WriteLine($"Parallel.For: {sw.ElapsedMilliseconds}ms");

        }

        static void Main17(string[] args)
        {
            Stopwatch sw = Stopwatch.StartNew();

            long total = 0;
            for (int i = 0; i < 100000000; i++)
            {
                Interlocked.Add(ref total, i);
            }
            sw.Stop();
            Console.WriteLine($"普通 for: {sw.ElapsedMilliseconds}ms, total={total}");

            total = 0;
            sw.Restart();
            Parallel.For(0, 100000000, i =>
            {
                Interlocked.Add(ref total, i);
            });
            sw.Stop();
            Console.WriteLine($"Parallel.For: {sw.ElapsedMilliseconds}ms, total={total}");

        }

        static void Main16(string[] args)
        {
            Stopwatch sa = Stopwatch.StartNew();
            //Parallel.For(0, 1000000, i =>
            //{
            //    Console.WriteLine($"i={i},线程{Thread.CurrentThread.ManagedThreadId}");
            //});
            for(int i=0;i< 1000000; i++)
            {
                Console.WriteLine($"i={i},线程{Thread.CurrentThread.ManagedThreadId}");
            }
            sa.Stop();
            Console.WriteLine($"耗时：{sa.ElapsedMilliseconds}ms");
        }

        static async Task Main15(string[] args)
        {
            ConcurrentDictionary<int, int> dic = new();
            dic.GetOrAdd(1, 1);
            Task t = WorkAsync();
             t.Wait();     // ← 先注释掉，跑一次
            //await t;         // ← 用 await，正常完成
            Console.WriteLine("main done");
        }

        static async Task WorkAsync()
        {
            await Task.Delay(3000);
            Console.WriteLine("WorkAsync 完成");
        }



        static async Task Main14()
        {
            object lockA = new object();
            object lockB = new object();

            Task t1 = Task.Run(() =>
            {
                lock (lockB)
                {
                    Thread.Sleep(1000);
                    Console.WriteLine("t2拿到lockB，等待lockA");
                    lock (lockA)
                    {
                        Console.WriteLine("t2拿到两把锁");
                    }
                }
            });

            Task t2 = Task.Run(() =>
            {
                lock (lockB)
                {
                    Thread.Sleep(1000);
                    Console.WriteLine("t1拿到lockA，等待lockB");
                    lock (lockA)
                    {
                        Console.WriteLine("t1拿到两把锁");
                    }
                }
            });

            await Task.WhenAll(t1, t2);
            Console.WriteLine("main done");

        }

        

        //static async Task Danger()
        //{
        //    await Task.Delay(1000);
        //    throw new InvalidOperationException("async void里的异常");
        //}
        ////static ConcurrentDictionary<string, string> cache = new();
        //static ConcurrentDictionary<string, Lazy<string>> cache = new();

        //static async Task<string> GetData(string key)
        //{
        //    //return cache.GetOrAdd(key, k =>
        //    //{
        //    //    Console.WriteLine($"创建数据: {k}");   // 观察创建了几次
        //    //    Thread.Sleep(1000);                     // 假装创建很耗时
        //    //    return $"data-of-{k}";
        //    //});

        //    Lazy<string> lazy = cache.GetOrAdd(key, k => new Lazy<string>(() =>
        //    {
        //        Console.WriteLine($"创建数据: {k}");   // 观察创建了几次
        //        Thread.Sleep(500);                     // 假装创建很耗时
        //        return $"data-of-{k}";
        //    }));

        //    return lazy.Value;

        //}

        //static async Task Main13(string[] args)
        //{

        //    //Task t = Task.Run(() =>
        //    //{
        //    //    for(int i = 0; i < 10; i++)
        //    //    {
        //    //        cache.AddOrUpdate(i,i,(k,v)=>v+1);
        //    //    }
        //    //});
        //    //Console.WriteLine(GetData("1").Result.ToString());
        //    Stopwatch sw = Stopwatch.StartNew();
        //    Console.WriteLine(await GetData("1"));

        //    List<Task> list = new List<Task>();
        //    for(int i = 0; i < 5; i++)
        //    {
        //        Task t = Task.Run(() =>
        //        {
        //            Console.WriteLine(GetData("user:1").Result.ToString());
        //        });
        //        list.Add(t);
        //    }

        //    foreach (Task t in list)
        //    {
        //        await Task.WhenAll(t);
        //        Console.WriteLine(cache.Count);
        //    }
        //    sw.Stop();
        //    Console.WriteLine($"耗时：{sw.ElapsedMilliseconds}ms");
        //}

        static async Task Main12(string[] args)
        {
            //ConcurrentDictionary<string, int> counts = new();
            Dictionary<string, int> counts = new();

            object locker = new object();

            List<Task> list = new List<Task>();
            for(int i = 0; i < 5; i++)
            {
                Task t = Task.Run(() =>
                {
                    for(int i = 0; i < 100000; i++)
                    {
                        //AddOrUpdate：不存在就加，存在就更新
                        //counts.AddOrUpdate("count", 1, (k, v) => v + 1);
                        lock (locker)
                        {
                            counts["count"] = counts.GetValueOrDefault("count", 0) + 1;
                        }
                    }
                });
                list.Add(t);
            }

            foreach(Task t in list)
            {
                await Task.WhenAll(t);
            }

            Console.WriteLine(counts["count"]);


        }

        static async Task Main11(string[] args)
        {
            CancellationTokenSource cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;

            Task t = Task.Run(() =>
            {
                for (int i = 0; i < 100; i++)
                {
                    //break是让任务正常跑完
                    //跑异常时让任务进入Cancelled状态--.net 官方认可的取消方式
                    token.ThrowIfCancellationRequested();   // 替代手写的 if + break
                    Console.WriteLine($"working: {i}");
                    Thread.Sleep(200);
                }
            },token);

            await Task.Delay(1000);
            cts.Cancel();

            try
            {
                await t;
                Console.WriteLine(t.Status);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine(t.Status);
                Console.WriteLine("任务被取消了");
            }

            Console.WriteLine("main done");
        }


        static async Task Main9(string[] args)
        {
            CancellationTokenSource cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;

            Task t = Task.Run(() =>
            {
                for(int i = 0; i < 100; i++)
                {
                    if (token.IsCancellationRequested)
                    {
                        Console.WriteLine("收到取消，退出");
                        break;
                    }
                    Console.WriteLine($"working:{i}");
                    Thread.Sleep(200);
                }
            });
            await Task.Delay(1000);
            Console.WriteLine(token.IsCancellationRequested);
            cts.Cancel();//不是中断线程，是有个标记表明要中断该线程，如果不检查这个标价，相当于没用
            Console.WriteLine(token.IsCancellationRequested);
            await t;
            Console.WriteLine("main done");
        }

        //static async Task Main8(string[] args)
        //{
        //    try
        //    {
        //       await Danger();
        //    }
        //    catch(Exception ex)
        //    {
        //        Console.WriteLine("抓到了：" + ex.Message);
        //    }

        //    await Task.Delay(2000);
        //    Console.WriteLine("main done");
        //}

        static async Task Main7(string[] args)
        {
            Task t = Task.Run(() =>
            {
                throw new InvalidCastException("任务里出错了");
            });

            await t;

            try
            {
                await t;
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("抓到了：" + ex.Message);
            }
            Console.WriteLine("main继续往下走");
        }

        static async Task Main6(string[] args)
        {
            Stopwatch sw = Stopwatch.StartNew();
            //Task work = Task.Run(() =>
            //{
            //    Thread.Sleep(5000);
            //    Console.WriteLine("work 完成");
            //});

            Task work = Task.Run(() =>
            {
                for (int i = 1; i <= 5; i++)
                {
                    Thread.Sleep(1000);
                    Console.WriteLine($"work: {i}, 线程 {Thread.CurrentThread.ManagedThreadId}");
                }
            });

            // 你写：循环 6 次，每次打印 "UI 还在响应"，然后 await Task.Delay(500)
            // 循环结束后再 await work
            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"UI 还在响应,线程 {Thread.CurrentThread.ManagedThreadId}"); // 每次暂停 500ms，但线程被释放
                await Task.Delay(500);
            }


            //await work 做两件事：

            //检查 work 有没有完成。没完成就把 Main 方法剩下的代码登记为「续集」，然后当前线程立刻返回线程池——这一步是「不阻塞」。
            //work 完成后，运行时把那个「续集」排到线程池上继续执行——所以 await 后面的代码依然要等 work 完成才跑

            Console.WriteLine($"before: {Thread.CurrentThread.ManagedThreadId}");
            await work;
            Console.WriteLine($"after:  {Thread.CurrentThread.ManagedThreadId}");

            //for (int i = 0; i < 6; i++)
            //{
            //    Console.WriteLine("UI 还在响应");
            //    await Task.Delay(500);
            //}
            Console.WriteLine("main done");
            sw.Stop();
            Console.WriteLine($"main:done,总耗时：{sw.ElapsedMilliseconds}ms");
        }


        static async Task Main5(string[] args)
        {
            ////Task:提交任务就是启动，不需要调用Start
            //Task t = Task.Run(() =>
            //{
            //    Console.WriteLine("task: " + Thread.CurrentThread.ManagedThreadId);
            //});

            //Task.WaitAll(t);   // 相当于之前的 Join
            //Console.WriteLine("main:done");
            //Task是直接把活交给线程池，让线程池分配线程去做
            List<Task> list = new List<Task>();
            for(int i = 0; i < 5; i++)
            {
                Task t = Task.Run(() =>
                {
                    Thread.Sleep(1000);
                    Console.WriteLine("task: " + Thread.CurrentThread.ManagedThreadId);
                });
                list.Add(t);
            }
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < 5; i++)
            {
                //await Task.WaitAll(list[i]);
            }
            sw.Stop();
            Console.WriteLine($"main:done,总耗时：{sw.ElapsedMilliseconds}ms");
        }

        //static void Main(string[] args)
        //{
        //    int counter = 0;
        //    object gate = new object();
        //    Thread t1 = new Thread(() =>
        //    {
        //        for(int i = 0; i < 50000; i++)
        //        {
        //            Interlocked.Increment(ref counter);
        //        }
                
        //    });
        //    Thread t2 = new Thread(() =>
        //    {
        //        for (int i = 0; i < 50000; i++)
        //        {
        //            Interlocked.Increment(ref counter);
        //        }
        //    });
        //    t1.Start();
        //    t2.Start();
        //    t1.Join();
        //    t2.Join();
        //    Console.WriteLine(counter);
        //}

        static void Main3(string[] args)
        {
            int counter = 0;
            object gate = new object();
            Thread t1 = new Thread(() =>
            {
                lock (gate)
                {
                    for (int i = 0; i < 500000; i++)
                    {
                        counter++;
                    }
                }
            });
            Thread t2 = new Thread(() =>
            {
                lock (gate)
                {
                    for (int i = 0; i < 500000; i++)
                    {
                        counter++;
                    }
                }
            });
            t1.Start();
            t2.Start();
            t1.Join();
            t2.Join();
            Console.WriteLine(counter);
        }

        static void Main2(string[] args)
        {
            Thread t = new Thread(() =>
            {
                Console.WriteLine("worker:start");
                Thread.Sleep(2000);
                Console.WriteLine("worker:end");
            });
            
            t.IsBackground = false;
            t.Start();
            Thread.Sleep(1000);
        }
        static void Main1(string[] args)
        {
            Stopwatch sw = Stopwatch.StartNew();
            List<Thread> list = new List<Thread>();
            for(int i = 0; i < 5; i++)
            {
                Thread worker = new Thread(() =>
                {
                    Thread.Sleep(1000);
                    Console.WriteLine("worker:" + Thread.CurrentThread.ManagedThreadId);
                });
                list.Add(worker);
            }
            // 2. 一口气全部启动
            foreach (var t in list)
            {
                t.Start();
            }

            // 3. 主线程等待所有线程执行完毕
            foreach (var t in list)
            {
                t.Join();
            }
            sw.Stop();
            Console.WriteLine($"main:done,总耗时：{sw.ElapsedMilliseconds}ms");
        }
    }
}
