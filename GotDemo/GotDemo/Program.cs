using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GotDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //переменные: количество слагаемых , индексная
            //переменная и знчаение суммы
            int n = 10, s=0, k=1;
            //отображение сообщения
            Console.Write("Cумма 1 + 3 + 5 +...+{0}= ",2*n-1);
            //использование метки
        myLabel:
            //добавялем слагаемое в сумму
            s += 2 * k - 1;
            //изменение индексной переменной 
            k++;
            //использование иструкции гото
            if (k <= n) goto myLabel;
            Console.WriteLine(s);
        }
    }
}
