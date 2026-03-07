using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arithmetic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "john";
            Console.WriteLine(name);

            int num = 15;
            Console.WriteLine(num);

            num = 20;
            Console.WriteLine(num);

            const int n = 14;
            //n = 20;
            // shows the error coz we cannot change it

            int num1 = 10;
            int num2 = 11;
            int num3 = num1 + num2;
            Console.WriteLine(" num1+num2 = " + num3);
            Console.WriteLine(num1 + num2);









        }
    }
}
