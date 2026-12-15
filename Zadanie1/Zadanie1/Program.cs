using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
namespace Zadanie1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //программа 
            /* в чем ее суть
             * пользоваель вводит ответа да или нет
             * есди да то она предлагает ввод числа
             * и идет сравнение чисел
             * по остатку и если он равен нулю при делении на 3 и 7 
             * ьто число делится если нет
             * то не делится
             * также обработка исключенйи
             * цикл while true
             * 
            */
            int number=0;
            string Message,answer;
            MessageBox.Show("Начало выполнения программы!");
            while(true){
                MessageBox.Show("хотите определить делиться ли ваше число на 3 или на 7?");
                MessageBox.Show("введите ответ да или нет");
                answer = Interaction.InputBox(
                "введдите ответ",
                "да или нет"
                );
                if(answer == "да")
                {
                    try
                    {
                        MessageBox.Show("введите пожалуйста число");
                        Double.Parse(
                        Interaction.InputBox(
                        "введите число",
                        "число"
                        )
                        );
                        if (number%3==0 || number %7 == 0)
                        {
                            MessageBox.Show("ваше число делиться на данные числа");
                        }
                        else
                        {
                            MessageBox.Show("ваше число не делиться ");
                        }

                        Message = "да это было число";
                        MessageBox.Show(Message);
                       
                    }
                    catch
                    {
                        MessageBox.Show(
                        "Ошибка надо было ввести число",
                        "введите по новой число",
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Warning
                        );
                    }
                    
                }
                else
                {
                    MessageBox.Show("вы не ввели число");
                    MessageBox.Show("хотите продолжить?");
                    break;

                }
                
            }
        }
    }
}
