using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace sumofarrar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 1, 2, 3, 4, 5, 6 };
            int sum = nums[0];
          for(int i =0;i<=5 ;i++)
            {
                sum += nums[i];
            }
          Console.WriteLine(sum);
        }
    }
}
