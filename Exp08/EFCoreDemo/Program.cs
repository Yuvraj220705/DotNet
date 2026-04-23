using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        using (var context = new AppDbContext())
        {
            var student = new Student()
            {
                Name = "Shivani",
                Age = 22,
                Email = "shivani@gmail.com"
            };

            context.Students.Add(student);
            context.SaveChanges();

            Console.WriteLine("Student Added Successfully");
        }
    }
}