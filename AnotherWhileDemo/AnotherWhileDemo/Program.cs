using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace AnotherWhileDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //программа демострирующая работу цикла while
            int n = 10, s = 0;
            //отображение сообщения
            Console.Write("Сумма  1 + 3 + 5 +...+{0} = ", 2 * n - 1);
            //оператор цикла
            while (n > 0)
            {
                s += 2 * n - 1;
                n--;
            }
            Console.WriteLine(s);
        }
    }
}
