
using System;

namespace SOLIDDemo
{
    // S - Single Responsibility Principle

    class Student
    {
        public string Name { get; set; }
        public int ID { get; set; }
    }

    class StudentPrinter
    {
        public void Print(Student student)
        {
            Console.WriteLine("Student Name: " + student.Name);
            Console.WriteLine("Student ID: " + student.ID);
        }
    }

    class StudentDataSave
    {
        public void Save(Student student)
        {
            Console.WriteLine("Student information saved in database");
        }
    }

    // O - Open/Closed Principle

    interface IOperations
    {
        int Calculate(int a, int b);
    }

    class Addition : IOperations
    {
        public int Calculate(int a, int b)
        {
            return a + b;
        }
    }

    class Subtraction : IOperations
    {
        public int Calculate(int a, int b)
        {
            return a - b;
        }
    }

    class Multiplication : IOperations
    {
        public int Calculate(int a, int b)
        {
            return a * b;
        }
    }

    // L - Liskov Substitution Principle

    class Bird
    {
        public virtual void Move()
        {
            Console.WriteLine("Bird is moving");
        }
    }

    class Sparrow : Bird
    {
        public override void Move()
        {
            Console.WriteLine("Sparrow is flying");
        }
    }

    class Penguin : Bird
    {
        public override void Move()
        {
            Console.WriteLine("Penguin is swimming");
        }
    }

    // I - Interface Segregation Principle

    interface IPrint
    {
        void Print();
    }

    interface IScan
    {
        void Scan();
    }

    class Printer : IPrint
    {
        public void Print()
        {
            Console.WriteLine("Printing document...");
        }
    }

    class Scanner : IScan
    {
        public void Scan()
        {
            Console.WriteLine("Scanning document...");
        }
    }

    // D - Dependency Inversion Principle

    interface IMessageService
    {
        void SendMessage(string message);
    }

    class EmailService : IMessageService
    {
        public void SendMessage(string message)
        {
            Console.WriteLine("Email Sent: " + message);
        }
    }

    class Notification
    {
        private IMessageService _messageService;

        public Notification(IMessageService messageService)
        {
            _messageService = messageService;
        }

        public void Notify(string message)
        {
            _messageService.SendMessage(message);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----- Single Responsibility Principle -----");

            Student student = new Student
            {
                ID = 1,
                Name = "Yuvi"
            };

            StudentPrinter printer = new StudentPrinter();
            printer.Print(student);

            StudentDataSave save = new StudentDataSave();
            save.Save(student);

            Console.WriteLine();
            Console.WriteLine("----- Open/Closed Principle -----");

            IOperations op;

            op = new Addition();
            Console.WriteLine("Addition: " + op.Calculate(10, 5));

            op = new Subtraction();
            Console.WriteLine("Subtraction: " + op.Calculate(10, 5));

            op = new Multiplication();
            Console.WriteLine("Multiplication: " + op.Calculate(10, 5));

            Console.WriteLine();
            Console.WriteLine("----- Liskov Substitution Principle -----");

            Bird bird1 = new Sparrow();
            bird1.Move();

            Bird bird2 = new Penguin();
            bird2.Move();

            Console.WriteLine();
            Console.WriteLine("----- Interface Segregation Principle -----");

            Printer p = new Printer();
            p.Print();

            Scanner s = new Scanner();
            s.Scan();

            Console.WriteLine();
            Console.WriteLine("----- Dependency Inversion Principle -----");

            IMessageService email = new EmailService();
            Notification notification = new Notification(email);
            notification.Notify("Welcome to SOLID Principles");

            Console.ReadLine();
        }
    }
}
