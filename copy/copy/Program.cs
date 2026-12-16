using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
namespace ConsoleApp107
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //программа проверки проверяемости ввода числа
            //программа работает так если пользователь 
            /*ввел число то у нас она работает
             * и там у нас будет использоваться ввод через
             * диалоговые окна
             * и будет использоваться та же обработка исключений 
             * try catch
             * разбор веток случаев
             * если пользователь ввел чисо то программа работает 
             * в блоке try
             * а если ввел не число а текст 
             * то catch
            */
            double number;
            MessageBox.Show("программа выполняется!", "начало");
            number = Int32.Parse(
            Interaction.InputBox(
            "введите число",
            "действительное число"
             )
             );
            //обработка исклбчений
            try
            {
                //попытка преобразовать строку в число
                number = Double.Parse(
                Interaction.InputBox(
                 "введите действительное число",
                 "ввод число"
                 )
                );
                if (number % 3 == 0 && number % 7 == 0)
                {
                    MessageBox.Show("ваше число делиться на 3 и на 7");
                }
                else
                {
                    MessageBox.Show("ваше число  не делиться на 3 и на 7");
                }
                MessageBox.Show("да это было число  и оно делиться на 3 и на 7 или нет");
            }
            catch
            {
                MessageBox.Show(
                "надо было ввести число",
                "сообщение с ошибкой",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning
                );
            }
        }
    }
}