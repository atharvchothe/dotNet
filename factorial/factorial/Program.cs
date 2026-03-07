using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace factorial
{
    internal class Program
    {
        static void Main(string[] args)

        {

            Console.WriteLine("Enter the number ");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine("Number = " + num);

            Console.WriteLine(+num);
            int fact = 1;

            for (int i = 1; i <= num; i++)
            {
                fact = fact * i;

            }
            Console.WriteLine("factorail = " + fact);
        }
    }
}
