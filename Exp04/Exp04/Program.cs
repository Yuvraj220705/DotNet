using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // 1. Delegate for Calculator
    delegate int Operation(int a, int b);

    // 2. Multicast Delegate
    delegate void Show();

    static void Main()
    {
        Console.WriteLine("===== 1. Calculator using Delegates =====");
        
        Operation op;

        op = Add;
        Console.WriteLine("Addition: " + op(10, 5));

        op = Sub;
        Console.WriteLine("Subtraction: " + op(10, 5));


        Console.WriteLine("\n===== 2. Multicast Delegate =====");

        Show s = Method1;
        s += Method2;
        s();   // calls both methods


        Console.WriteLine("\n===== 3. Lambda Expression =====");

        Func<int, int> square = x => x * x;
        Console.WriteLine("Square of 5: " + square(5));


        Console.WriteLine("\n===== 4. Sort List using Lambda =====");

        List<int> nums = new List<int> { 5, 2, 8, 1 };
        nums.Sort((a, b) => a.CompareTo(b));

        Console.WriteLine("Sorted List:");
        foreach (var n in nums)
            Console.Write(n + " ");


        Console.WriteLine("\n\n===== 5. Industry Usage =====");
        Console.WriteLine("Delegates: Used in events, callbacks, async programming");
        Console.WriteLine("Lambda: Used in LINQ, filtering, functional programming");


        Console.WriteLine("\n===== 6. LINQ Query =====");

        int[] numbers = { 1, 2, 3, 4, 5, 6 };

        // Query Syntax
        var evenQuery = from n in numbers
                        where n % 2 == 0
                        select n;

        Console.WriteLine("Even numbers (Query Syntax):");
        foreach (var n in evenQuery)
            Console.Write(n + " ");

        // Method Syntax
        var evenMethod = numbers.Where(n => n % 2 == 0);

        Console.WriteLine("\nEven numbers (Method Syntax):");
        foreach (var n in evenMethod)
            Console.Write(n + " ");
    }

    // Calculator Methods
    static int Add(int a, int b) => a + b;
    static int Sub(int a, int b) => a - b;

    // Multicast Methods
    static void Method1() => Console.WriteLine("Method 1 Executed");
    static void Method2() => Console.WriteLine("Method 2 Executed");
}