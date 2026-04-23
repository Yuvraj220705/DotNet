using System;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();

        Task t1 = Task1();
        Task t2 = Task2();
        Task t3 = Task3();

        await Task.WhenAll(t1, t2, t3);

        sw.Stop();

        Console.WriteLine($"\nTotal Time Taken: {sw.ElapsedMilliseconds} ms");
        Console.ReadLine();
    }

    public static async Task Task1()
    {
        Console.WriteLine("Task 1 Starting...");
        await Task.Delay(4000);
        Console.WriteLine("Task 1 Completed");
    }

    public static async Task Task2()
    {
        Console.WriteLine("Task 2 Starting...");
        await Task.Delay(2000);
        Console.WriteLine("Task 2 Completed");
    }

    public static async Task Task3()
    {
        Console.WriteLine("Task 3 Starting...");
        await Task.Delay(5000);
        Console.WriteLine("Task 3 Completed");
    }
}