using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;

namespace constructor
{
    internal class car
    {
        public string model;
        public car()
        {
            Console.WriteLine("constructor is called :");
            model = "BMW";
        }
        static void Main(string[] args)
        {
            car ford = new car();
            Console.WriteLine(ford.model);  

        }
    }
}
