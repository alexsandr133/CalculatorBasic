using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
namespace anotherswitchDemo
{
    internal class AnotherSwirhDemo
    {
        static void Main(string[] args)
        {   //программа для демострации switch но с пустыми кейсами
            //переменная для запоминания введенного числа
            int number;
            //переменная для текста сообщения
            string txt = ""; //начальное значение переменной
            //считывание числа
            number = Int32.Parse(
             Interaction.InputBox(
             "введите число",
             "число"     
            )
            );
            //проверка введенного числа в переменной number
            switch (number)
            {
                case 1: //если значение 1
                case 9: //если значение 9
                    //текст сообщение 
                    txt = "Вы ввели нечетное, \n но не простое число";
                    break;
                case 2:
                case 3:
                case 5:
                case 7:
                    txt = "вы ввели простое число";
                    break;
                case 4:
                case 8:
                    txt = "вы ввели число степени двойки";
                    break;
                case 6:
                    txt = "вы ввели совершенное число, 6 совершенное число";
                    break;
                default:
                    txt = "вы ввели число не входящее в диапазон";
                    break;

            }
            //отображение диалогового окна с сообщением
            MessageBox.Show(txt, "число");

        }
    }
}
