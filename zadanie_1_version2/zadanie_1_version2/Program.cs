using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
namespace zadanie_1_version2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //вторая версия программы для нашего первого задания
            //в ней уже цикл while
            //и та же обрабюотка исключенй
            int number1, number2;
            string message;
            MessageBox.Show("начало выполнения программы");
            while(true)
            {
                string answer = Interaction.InputBox(
                "введите ответ да или  нет",
                "и хотите вы продолжить опредение числа и его делимости"
                );
                switch (answer)
                {
                    case "да":
                        try
                        {
                            number1 = (int)Double.Parse(
                              Interaction.InputBox(
                              "введите число",
                              "число"
                            )
                            );
                            number2 = (int)Double.Parse(
                              Interaction.InputBox(
                              "введите число",
                              "число"
                            )
                            );
                            if (number1 > number2)
                            {
                                MessageBox.Show($"число {number1} больше числа {number2} ");
                            }
                            if (number1 < number2)
                            {
                                MessageBox.Show($"число {number1} меньше числа {number2} ");
                            }
                            else
                            {
                                MessageBox.Show("вы не введи число");
                            }
                        }
                        catch { 
                        
                            MessageBox.Show(
                            "надо было ввести число",
                            "число не введено",
                            MessageBoxButtons.OKCancel
                            );
                        }
                        break;
                    default:
                        MessageBox.Show("Пока");
                        break;
                }
                        
            }
            }

        }
    }
            
        
    

