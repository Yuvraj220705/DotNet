using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exp02_oop.cs 
{
    class Animal
{
    public string Name { get; set; }
    public void Speak()
    {
        Console.WriteLine("The animal makes a sound.");
    }
}
internal class Program
{
    static void Main(string[] args)
    {
        Animal myAnimal = new Animal();
        myAnimal.Name = "Buddy";
        //myAnimal.Speak();
        Console.WriteLine("Animal Name: " + myAnimal.Name);
        myAnimal.Speak();
    }
}
}

    //class Person
    //{
    //    public string FirstName { get; set; }
    //    public string LastName { get; set; }
    //    public void Introduce()
    //    {
    //        Console.WriteLine("Hello, my name is " + FirstName + " " + LastName);
    //    }
    //}
    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Person person = new Person();
    //        person.FirstName = "John";
    //        person.LastName = "Doe";
    //        person.Introduce();
    //    }
    //}

//class Bank
//{
//    private int accountNumber;
//    public double balance;
//    public Bank(int accountNumber, double balance)
//    {
//        this.accountNumber = accountNumber;
//        this.balance = balance;
//    }
//    public double Getbalace()
//    {
//        return balance;
//    }
//}
//class Proogram
//{
//    static void Main(String[] args)
//   {
    
//        Bank bank  = new Bank(123456, 1000.50);
//        Console.WriteLine("Account Balance: " + bank.Getbalace());

//    }
//}

//class Car
//{
//    private int cID { get; set; }
//    public string cName { get; set; }
//   public void CarInfo() { 
    
//        Console.WriteLine("This is my car " + cName + " with ID " + cID);

//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {

//            Car car = new Car();
//            car.cID = 150;
//            car.cName = "Musttang";
//            car.CarInfo();
        
//        }
//    }
    
//}