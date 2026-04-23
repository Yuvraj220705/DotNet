using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
           //variables
            int mynum = 7;
            string myname = "johnny";
            bool mybool = true;
            char mychar = 'D';
            double mydouble = 5.99;

            Console.WriteLine(myname + "  " + mynum + "  " + mybool + "  " + mychar + "  " + mydouble);
            //Console.WriteLine(mynum);

            //constant

            const int myconstant = 10;
            //myconstant = 15; // This will cause an error
            Console.WriteLine(myconstant);

            //multiple variables
            string name = "Yuvi";
            string surname = "Boli";
            Console.WriteLine(name +"  " + surname);

            //type casting
            //implicite casting
            int mynumber = 123;
            double myDoublenumber = mynumber;

            Console.WriteLine(myDoublenumber);

            //explicite casting

            double mydoubleint = 123.1234;
            int myint =(int)mydoubleint;
            Console.WriteLine(myint);

            bool bool1 = true;
            //Console.WriteLine(Convert.ToString(bool1));
            Console.WriteLine(bool1);
        }
    }
}
