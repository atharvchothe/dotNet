using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program // methods kaa address is stored,
    {
        private  void fname()
        {
            Console.WriteLine("Funtion1 call");
        }
        private void fname2()
        {
            Console.WriteLine("Fution2 call");
        }
        private void fname3()
        {
            Console.WriteLine("Fution3 call");
        }


        public delegate void mydelegate();
          

        static void Main(string[] args)
        {
        
            Program p = new Program();
            mydelegate del = new mydelegate(p.fname);
            //mydelegate del2 = new mydelegate(p.fname2);
            //del();
            //del2();
            del += p.fname2;
            del -= p.fname2;
            del += p.fname3;
            del();

        }
    }
}
//  