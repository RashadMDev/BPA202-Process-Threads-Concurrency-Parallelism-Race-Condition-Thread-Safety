using System.Diagnostics;
namespace Process__Threads__Concurrency__Parallelism__Race_Condition__Thread_Safety;

class Program
{
    static int balance = 1000;
    static object balanceLock = new object();
    static void Main(string[] args)
    {


        Parallel.Invoke(
() => WithdrawMoney(100, "Rashad"),
() => WithdrawMoney(100, "Nihad"),
() => WithdrawMoney(100, "Farhad"),
() => WithdrawMoney(100, "Malik"),
() => WithdrawMoney(100, "Gunel")
    );



        async void WithdrawMoney(int amount, string accountOwner)
        {

            await Task.Delay(600); // DB datas
            lock (balanceLock)
            {
                System.Console.WriteLine("------------------------------");
                System.Console.WriteLine($"{accountOwner} hesabından {amount} AZN çıxarılır.");
                int currentBalance = balance;
                Thread.Sleep(600);
                currentBalance -= amount;
                balance = currentBalance;
                System.Console.WriteLine($"Yeni balans: {balance} AZN");
                System.Console.WriteLine($"{accountOwner} əməliyyatı tamamlandı.");
                System.Console.WriteLine("------------------------------");

            }

        }

        // void DoWork(string name)
        // {
        //     for (int i = 1; i <= 5; i++)
        //     {
        //         Console.WriteLine($"{name} - Step {i}");
        //         Thread.Sleep(3000);
        //     }
        // }

        // Thread t1 = new Thread(() => DoWork("Task 1"));
        // Thread t2 = new Thread(() => DoWork("Task 2"));

        // t1.Start();
        // t2.Start();

        // System.Console.WriteLine("Main Thread Started");
        // Thread t1 = new Thread(() =>
        //         {
        //             for (int i = 0; i <= 1000; i++)
        //             {
        //                 System.Console.WriteLine("1 Thread: " + i);
        //                 Thread.Sleep(300);
        //             }
        //         });

        // Thread t2 = new Thread(() =>
        // {
        //     for (int i = 0; i <= 1000; i++)
        //     {
        //         System.Console.WriteLine("2 Thread: " + i);
        //         Thread.Sleep(300);
        //     }
        // });

        // t1.Start();
        // t2.Start();

        // System.Console.WriteLine("Main Thread Ended");



        // Parallel.For(0, 1000, i =>
        // {
        //     System.Console.WriteLine("Parallel Thread: " + i);
        // });

        // Parallel.For(0, 500, i =>
        // {
        //     System.Console.WriteLine("Parallel Thread 2: " + i);
        // });


        // for (int i = 0; i <= 1000; i++)
        // {
        //     System.Console.WriteLine("1 Thread: " + i);
        // }
        // for (int i = 0; i <= 1000; i++)
        // {
        //     System.Console.WriteLine("2 Thread: " + i);
        // }


        #region Thread and Process
        // Process.Start("Spotify");
        // try
        // {
        //     ProcessStartInfo startInfo = new ProcessStartInfo("open", "-a Spotify");
        //     startInfo.UseShellExecute = false; // Mac üçün false
        //     Process.Start(startInfo);
        // }
        // catch (Exception ex)
        // {
        //     Console.WriteLine("Spotify açılmadı: " + ex.Message);
        // }


        // var process = Process.GetProcesses();
        // foreach (var item in process)
        // {
        //     System.Console.WriteLine($"Process Name: {item.ProcessName} | Id: {item.Id}");
        // }

        // Thread t1 = new Thread(() => { System.Console.WriteLine("My t1 Thread Message"); });
        // Thread t2 = new Thread(() => { System.Console.WriteLine("My t2 Thread Message"); });
        // Thread t3 = new Thread(() => { System.Console.WriteLine("My t3 Thread Message"); });
        // t1.Start();
        // t2.Start();
        // t3.Start();


        // System.Console.WriteLine("My Main Thread Message");

        // Thread t1 = new Thread(() =>
        //         {
        //             Console.WriteLine("Hello, World!");
        //         });
        // Thread t2 = new Thread(() =>
        // {
        //     for (int i = 0; i < 100; i++)
        //     {
        //         System.Console.WriteLine(i);
        //     }
        // });
        // Thread t3 = new Thread(() =>
        // {
        //     void PrintHello()
        //     {
        //         System.Console.WriteLine("Hello from PrintHello method!");
        //     }
        //     PrintHello();
        // });
        // Thread t4 = new Thread(() =>
        // {
        //     string[] students = { "Alice", "Bob", "Charlie" };
        //     foreach (var student in students)
        //     {
        //         System.Console.WriteLine(student);
        //     }
        // });

        // t1.Start();
        // t2.Start();
        // t3.Start();
        // t4.Start();
        // System.Console.WriteLine("My Main Thread Message");
        #endregion

        #region Synch
        // Console.WriteLine("Hello, World!");

        // for (int i = 0; i < 100; i++)
        // {
        //     System.Console.WriteLine(i);
        // }

        // void PrintHello()
        // {
        //     System.Console.WriteLine("Hello from PrintHello method!");
        // }
        // PrintHello();

        // string[] students = { "Alice", "Bob", "Charlie" };
        // foreach (var student in students)
        // {
        //     System.Console.WriteLine(student);
        // }
        #endregion
    }
}
