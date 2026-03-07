using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methods
{
    internal class person
    {
        public int age=12;
        string name = "abc";

        public void info()
        {
            Console.WriteLine("info about the person");
        }
        static void Main(string[] args)
        {
            person p = new person();
            Console.WriteLine(p.name);
            Console.WriteLine(p.age);
            p.info(); 
            
            person p2 =new person();
            p2.name = "def";
            p2.age = 23;

            Console.WriteLine(p2.name);
            Console.WriteLine(p2.age);
        }
    }
}
