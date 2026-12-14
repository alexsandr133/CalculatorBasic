using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
namespace ConsoleApp1
{
    internal class SwitchDemo
    {
        static void Main(string[] args)
        {
            //переменная для запоминания введенного числа
            int number;
            //переменная для записи названия числа
            string name;
            //cчитывание числа
            number = Int32.Parse(
             Interaction.InputBox(
            "введите число",
            "ввод числа"
            )
            );
            //использование оператора для 
            //определения названия числа
            switch (number)
            {
                case 1:
                  name = "единица";
                  break;
                case 2:
                  name = "двойка";
                  break;
                case 3:
                  name = "тройка";
                  break;
                case 4:
                  name = "четверка";
                  break;
                case 5:
                  name = "пятерка";
                  break;
                default:
                  name = "вы  не ввели не число";
                  break;
            }
            //отображение сообщения
            MessageBox.Show(name, "число");
        }
    }
}
