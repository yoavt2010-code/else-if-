using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    internal class Program
    {
        static void Even()
        {
            Console.WriteLine("enter a number");
            int num = int.Parse(Console.ReadLine());

            if (num % 2 == 0)
                Console.WriteLine("the number is even");
            else
                Console.WriteLine("the number is odd");

        }
        static void Temp()
        {
            Console.WriteLine("enter the temp");
            int temp = int.Parse(Console.ReadLine());

            if (temp < 0)
                Console.WriteLine("קפוא");
            else if (temp < 30)
                Console.WriteLine("נעים");
            else
                Console.WriteLine("חם מאד");



        }
        static void Password()
        {

            Console.WriteLine("enter your password");
            int password = int.Parse(Console.ReadLine());

            if (password == 1234)
                Console.WriteLine("סיסמה נכונה");


            else
                Console.WriteLine("סיסמה לא נכונה");



        }
        static void Main(string[] args)
        {
            Password();
            Temp();
            Even();
        }
    }
}