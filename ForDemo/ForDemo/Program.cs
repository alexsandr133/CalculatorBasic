using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 10, k, s = 0;
            Console.Write("Сумма 1 + 3 + 5 +...+{0} ",2*n-1);
            //оператор цикла 
            for(k=1; k<= n; k++)
            {
                s += 2 * k - 1;
            }
            Console.WriteLine(s);
        }
    }
}
