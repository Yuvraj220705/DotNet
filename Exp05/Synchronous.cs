using System.Diagnostics;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();

        Task1();
        Task2();
        Task3();

        sw.Stop();

        Console.WriteLine($"\nTotal Time Taken: {sw.ElapsedMilliseconds} ms");
        Console.ReadLine();
    }

    public static void Task1()
    {
        Console.WriteLine("Task 1 Starting...");
        Thread.Sleep(4000);
        Console.WriteLine("Task 1 Completed");
    }

    public static void Task2()
    {
        Console.WriteLine("Task 2 Starting...");
        Thread.Sleep(2000);
        Console.WriteLine("Task 2 Completed");
    }

    public static void Task3()
    {
        Console.WriteLine("Task 3 Starting...");
        Thread.Sleep(5000);
        Console.WriteLine("Task 3 Completed");
    }

}