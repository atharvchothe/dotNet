using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Experiment5
{


    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Program Started");

            // Calling asynchronous method
            await LongProcess();

            Console.WriteLine("Program Finished");
        }

        // Asynchronous Method
        public static async Task LongProcess()
        {
            Console.WriteLine("Long process started...");

            // Simulating a long running task (3 seconds delay)
            await Task.Delay(3000);

            Console.WriteLine("Long process completed");
        }
    }
}