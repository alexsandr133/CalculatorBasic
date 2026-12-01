using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using System.Windows.Forms;
namespace ConsoleApp106
{
    internal class TryCatchDemo
    {
        static void Main(string[] args)
        {
            //программа обработки исключений
            MessageBox.Show("выполняется программа!","Начало");
            //перехват и обработка исключений
            try
            {
                //попытка преобразовать текст в число
                Double.Parse(
                Interaction.InputBox(
                "Введите действительное число",        
                "число"       
                )
                );
                MessageBox.Show("да это было число!", "число");
            }
            catch
            {
                //отображение сообщения
                MessageBox.Show(
                "надо было ввести число",
                "ошибка",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning
                );
            }
            MessageBox.Show("программа завершена!","Завершение");

        }
    }
}
