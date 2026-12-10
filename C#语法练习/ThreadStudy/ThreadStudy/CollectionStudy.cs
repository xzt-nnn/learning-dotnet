using System;
using System.Collections.Generic;
using System.Linq;

namespace ThreadStudy
{
    internal class CollectionStudy
    {
        static void Main(string[] args)
        {
            ListDemo();
            DictionaryDemo();
            HashSetDemo();
            QueueDemo();
            StackDemo();
            SortedDemo();
            LinkedListDemo();
            PriorityQueueDemo();
            LinqDemo();
        }

        // ===== List<T>：动态数组，对标 Java ArrayList =====
        static void ListDemo()
        {
            Console.WriteLine("===== List<T> =====");
            List<int> list = new List<int> { 3, 1, 2 };

            list.Add(4);                    // 尾部追加
            list.Insert(0, 9);              // 指定位置插入
            list[1] = 8;                    // 按下标修改

            Console.WriteLine($"Count={list.Count}, Contains(2)={list.Contains(2)}, IndexOf(2)={list.IndexOf(2)}");
            Console.WriteLine("遍历: " + string.Join(", ", list));

            list.Remove(8);                 // 删除首个匹配元素
            list.RemoveAt(0);               // 按下标删除
            list.RemoveAll(x => x > 3);     // 批量删除
            Console.WriteLine("删除后: " + string.Join(", ", list));

            list.Clear();
            Console.WriteLine($"Clear 后 Count={list.Count}");
        }

        // ===== Dictionary<K,V>：哈希表 =====
        static void DictionaryDemo()
        {
            Console.WriteLine("\n===== Dictionary<K,V> =====");
            Dictionary<string, int> scores = new Dictionary<string, int>
            {
                ["Alice"] = 90,
                ["Bob"] = 80
            };

            scores.Add("Cindy", 85);
            scores["Bob"] = 95;             // 索引器：存在则改，不存在则加

            Console.WriteLine($"Count={scores.Count}, Alice={scores["Alice"]}");

            // 推荐 TryGetValue：key 不存在时不抛异常
            if (scores.TryGetValue("Tom", out int tom))
                Console.WriteLine($"Tom={tom}");
            else
                Console.WriteLine("Tom 不存在");

            Console.WriteLine($"ContainsKey(Bob)={scores.ContainsKey("Bob")}");
            foreach (var kv in scores)
                Console.WriteLine($"  {kv.Key}: {kv.Value}");

            scores.Remove("Cindy");
            Console.WriteLine($"删除 Cindy 后 Count={scores.Count}");
        }

        // ===== HashSet<T>：不重复集合=====
        static void HashSetDemo()
        {
            Console.WriteLine("\n===== HashSet<T> =====");
            HashSet<int> a = new HashSet<int> { 1, 2, 3 };
            HashSet<int> b = new HashSet<int> { 2, 3, 4 };

            Console.WriteLine($"Add(3) 重复时返回={a.Add(3)}");   // false，已存在
            a.Add(5);
            Console.WriteLine($"Contains(5)={a.Contains(5)}");

            HashSet<int> union = new HashSet<int>(a);
            union.UnionWith(b);                                  // 并集
            Console.WriteLine("并集: " + string.Join(", ", union));

            HashSet<int> inter = new HashSet<int>(a);
            inter.IntersectWith(b);                              // 交集
            Console.WriteLine("交集: " + string.Join(", ", inter));

            HashSet<int> diff = new HashSet<int>(a);
            diff.ExceptWith(b);                                  // 差集
            Console.WriteLine("差集: " + string.Join(", ", diff));

            a.Remove(5);
            Console.WriteLine($"Remove(5) 后 Contains(5)={a.Contains(5)}");
        }

        // ===== Queue<T>：先进先出=====
        static void QueueDemo()
        {
            Console.WriteLine("\n===== Queue<T> =====");
            Queue<string> q = new Queue<string>();
            q.Enqueue("A");
            q.Enqueue("B");
            q.Enqueue("C");

            Console.WriteLine($"Peek(只看不取)={q.Peek()}, Count={q.Count}");
            Console.WriteLine($"Dequeue={q.Dequeue()}");         // A
            Console.WriteLine($"Dequeue={q.Dequeue()}");         // B

            if (q.TryDequeue(out string? item))                  // 更安全，不抛异常
                Console.WriteLine($"TryDequeue={item}");

            Console.WriteLine("遍历: " + string.Join(", ", q));
        }

        // ===== Stack<T>：后进先出=====
        static void StackDemo()
        {
            Console.WriteLine("\n===== Stack<T> =====");
            Stack<string> s = new Stack<string>();
            s.Push("A");
            s.Push("B");
            s.Push("C");

            Console.WriteLine($"Peek={s.Peek()}, Count={s.Count}");  // C
            Console.WriteLine($"Pop={s.Pop()}");                    // C
            Console.WriteLine($"Pop={s.Pop()}");                    // B

            if (s.TryPop(out string? item))
                Console.WriteLine($"TryPop={item}");               // A

            Console.WriteLine("遍历(栈顶→栈底): " + string.Join(", ", s));
        }

        // ===== SortedDictionary / SortedSet：自动排序，对标 TreeMap / TreeSet =====
        static void SortedDemo()
        {
            Console.WriteLine("\n===== SortedDictionary / SortedSet =====");
            SortedDictionary<int, string> sd = new SortedDictionary<int, string>
            {
                [3] = "C",
                [1] = "A",
                [2] = "B"
            };
            Console.WriteLine("按键排序: " + string.Join(", ", sd.Select(kv => $"{kv.Key}={kv.Value}")));

            SortedSet<int> ss = new SortedSet<int> { 5, 1, 3 };
            Console.WriteLine("SortedSet: " + string.Join(", ", ss));
            Console.WriteLine($"Min={ss.Min}, Max={ss.Max}");
        }

        // ===== LinkedList<T>：双向链表=====
        static void LinkedListDemo()
        {
            Console.WriteLine("\n===== LinkedList<T> =====");
            LinkedList<int> ll = new LinkedList<int>();
            ll.AddLast(2);
            ll.AddFirst(1);
            ll.AddLast(3);
            Console.WriteLine("遍历: " + string.Join(", ", ll));

            ll.RemoveFirst();
            ll.RemoveLast();
            ll.AddAfter(ll.First!, 9);                           // 在第一个节点后插入
            Console.WriteLine("操作后: " + string.Join(", ", ll));
        }

        // ===== PriorityQueue<T,P>：优先级队列=====
        static void PriorityQueueDemo()
        {
            Console.WriteLine("\n===== PriorityQueue<T,P> =====");
            PriorityQueue<string, int> pq = new PriorityQueue<string, int>();
            pq.Enqueue("低", 10);
            pq.Enqueue("高", 1);
            pq.Enqueue("中", 5);

            Console.WriteLine($"Peek={pq.Peek()}");              // 数字小的先出
            while (pq.Count > 0)
                Console.WriteLine($"Dequeue={pq.Dequeue()}");
        }

        // ===== LINQ：查询集合的常用方式 =====
        static void LinqDemo()
        {
            Console.WriteLine("\n===== LINQ 常用查询 =====");
            List<int> nums = new List<int> { 5, 2, 8, 1, 9, 3 };

            Console.WriteLine("偶数: " + string.Join(", ", nums.Where(x => x % 2 == 0)));
            Console.WriteLine("翻倍: " + string.Join(", ", nums.Select(x => x * 2)));
            Console.WriteLine("升序: " + string.Join(", ", nums.OrderBy(x => x)));
            Console.WriteLine($"Any(>8)={nums.Any(x => x > 8)}, Count(>3)={nums.Count(x => x > 3)}");
            Console.WriteLine($"FirstOrDefault(>10)={nums.FirstOrDefault(x => x > 10)}");
        }
    }
}
