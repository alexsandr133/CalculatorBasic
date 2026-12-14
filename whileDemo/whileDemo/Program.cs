using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace whileDemo
{
    internal class WhileDemo
    {
        static void Main(string[] args)
        {
            //количество слагаемых в сумме, индексная
            //переменная и значение суммы
            int n = 10, k = 1, s = 0;
            //отображение сообщения
            Console.Write("Сумма 1 + 3 + 5 +...+ {0} = ", 2*n-1);
            //оператор цикла
            while (k <= n)
            {
                s += 2 * k - 1;
                k++;
            }
            //отображение вычисленного значения
            Console.WriteLine(s);
        }
    }
}
