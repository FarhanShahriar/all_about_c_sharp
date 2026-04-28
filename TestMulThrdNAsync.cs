using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace cSharpPrac
{
    public class TestMulThrdNAsync
    {
        public async Task DoIt()
        {
            //mulThread();
            //await testAsync();
            //testSynchronization();
            //testInterlocked();
            //testContinueWith();
        }

        private void testContinueWith()
        {
            int i = 0;
            Task.Run(() => {
                i += 10;
                Console.WriteLine("chain 1");
            }).ContinueWith((task) =>
            {
                i += 10;
                Console.WriteLine("chain 2");
            }).ContinueWith((task) =>
            {
                i += 10;
                Console.WriteLine("chain 3");
            });
            Thread.Sleep(2000);
            Console.WriteLine(i);
        }

        private void testInterlocked()
        {
            int i = 0;
            for (int j = 0; j < 10; j++) 
            {
                new Thread(() => {
                    for (int k = 0; k < 10; k++)
                    {
                        Interlocked.Increment(ref i);
                    }
                }).Start();
            }
            Thread.Sleep(1000);
            Console.WriteLine(i);
        }

        private void testSynchronization()
        {
            //testLock();
            //testMonitor();
            //testMRE();
            //testMutex();
            testSemaphor();
        }

        //if we ever to control a subset of threads. like 2 out of 5.
        Semaphore semaphore = new Semaphore(2, 2);
        private void testSemaphor()
        {
            for (int i = 0; i < 5; i++)
            {
                new Thread(() =>
                {
                    Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " waiting..");
                    semaphore.WaitOne();
                    Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " writing..");
                    Thread.Sleep(3000);
                    Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " writing completed..");
                    semaphore.Release();
                }).Start();
            }
        }

        //we want one thread to access 1 block of code
        //but even between MULTIPLE processes.
        //Like multiple process trying to write to a single file.
        //this works on OS level
        Mutex _mutex = new Mutex();
        private void testMutex()
        {
            for (int i = 0; i < 5; i++)
            {
                new Thread(() =>
                {
                    Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " waiting..");
                    _mutex.WaitOne();
                    Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " writing..");
                    Thread.Sleep(3000);
                    Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " writing completed..");
                    _mutex.ReleaseMutex();
                }).Start();
            }
        }

        // if we want to block other threads when 1 specific thread is doing something.
        // imagine file write and read
        ManualResetEvent _mre = new ManualResetEvent(false);
        private void testMRE()
        {
            for (int i = 0; i < 5; i++)
            {
                new Thread(() =>
                {
                    Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " waiting..");
                    _mre.WaitOne();
                    Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " reading..");
                    Thread.Sleep(1000);
                    Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " reading completed..");
                }).Start();
            }
            new Thread(() =>
            {
                Thread.Sleep(500);
                Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " writing..");
                _mre.Reset();
                Thread.Sleep(5000);
                Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " writing done..");
                _mre.Set();
            }).Start();
        }

        private void testLock()
        {
            for (int i = 0; i < 5; i++)
            {
                new Thread(() =>
                {
                    M1();
                }).Start();
            }
        }

        private void M1()
        {
            // to ensure a block of code is accessed once one at a time.
            // This is APPDOMAIN, not OS level.
            lock (this)
            {
                Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " started..");
                Thread.Sleep(1000);
                Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " finished..");
            }
        }

        private void testMonitor()
        {
            for (int i = 0; i < 5; i++)
            {
                new Thread(() =>
                {
                    M2();
                }).Start();
            }
        }

        private void M2()
        {
            try
            {
                // same as lock just a little more flexible
                Monitor.Enter(this);
                Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " started..");
                Thread.Sleep(1000);
                Console.WriteLine(Thread.CurrentThread.ManagedThreadId + " finished..");
            }
            catch (Exception)
            {
                Console.WriteLine("exception");
            }
            finally
            {
                Monitor.Exit(this);
            }
        }

        private async Task testAsync()
        {
            //await FailedAsyncExample();
            await successfulAsyncExample();
        }

        private async Task successfulAsyncExample()
        {
            Console.WriteLine("staring work..");
            Stopwatch sw = Stopwatch.StartNew();
            sw.Start();
            // both the below way work!
            //Task<long> task1 = BlockingMethod(5, 4);
            //Task<long> task2 = BlockingMethod(5, 4);
            //Task<long> task3 = BlockingMethod(5, 4);
            List<Task<long>> tasks = new List<Task<long>>();
            tasks.Add(BlockingMethod(5, 7));
            tasks.Add(BlockingMethod(5, 7));
            tasks.Add(BlockingMethod(5, 7));
            Console.WriteLine("doing other work..");
            int x = 0;
            for (int i = 0; i < 1_000_000_000; i++)
            {
                x++;
            }
            Console.WriteLine("other work done");
            //long result = await task1;
            //result += await task2;
            //result += await task3;
            await Task.WhenAll(tasks);
            long result = 0;
            foreach (Task<long> task in tasks)
            {
                result += task.Result;
            }
            sw.Stop();
            Console.WriteLine("time taken: " + sw.Elapsed.ToString());
            Console.WriteLine(result);
        }

        private async Task FailedAsyncExample()
        {
            Console.WriteLine("staring work..");
            Stopwatch sw = Stopwatch.StartNew();
            sw.Start();
            long result = await BlockingMethod(5, 4);
            result += await BlockingMethod(4, 9);
            result += await BlockingMethod(90, 99);
            Console.WriteLine("doing other work..");
            int x = 0;
            for (int i = 0; i < 1_000_000_000; i++)
            {
                x++;
            }
            Console.WriteLine("other work done");
            sw.Stop();
            Console.WriteLine("time taken: " + sw.Elapsed.ToString());
            Console.WriteLine(result);
        }

        private async Task<long> BlockingMethod(int x, int y)
        {
            long result = 0;
            using (HttpClient client = new HttpClient())
            {
                Console.WriteLine("request sent..");
                string str = await client.GetStringAsync("https://goku.sx/home");
                Console.WriteLine("request received..");
                result = str.Length + x + y;
            }
            return result;
        }

        private void mulThread()
        {
            Thread main = Thread.CurrentThread;
            Console.WriteLine("main thread id: " + main.ManagedThreadId);
            main.Name = "main";
            Console.WriteLine("main thread name: " + main.Name);
            Thread t1 = new Thread(sleepingMethod);
            int x = 50_000;
            Thread t2 = new Thread(() => M1(x, 10_000));
            t1.Start();
            t2.Start();
            Console.WriteLine("doing other works..");
            Thread.Sleep(100);
            Console.WriteLine("waiting for threads to finish..");
            t1.Join();
            t2.Join();
            Console.WriteLine("work done..");
        }

        private void sleepingMethod()
        {
            Console.WriteLine("t1 sleeping for 2 sec..");
            Thread.Sleep(2000);
            Console.WriteLine("t1 woke after 2 sec..");
        }

        private void M1(int x, int y)
        {
            Console.WriteLine("t2 counting..");
            for (int i = 0; i < 100_000_000; i++)
            {
                x++;
                y--;
            }
            Console.WriteLine("counting complete");
            Console.WriteLine("x: " + x);
            Console.WriteLine("y: " + y);
        }
    }
}
