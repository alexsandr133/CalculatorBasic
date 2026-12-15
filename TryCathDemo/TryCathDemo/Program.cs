using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
namespace TryCathDemo
{
    internal class TryCatchDemo
    {
        static void Main(string[] args)
        {
            //программа 
            //тут будет обработка исклбючений
            //текст о начале выполения программы
            MessageBox.Show("начало выполнения программы!","начало");
            //перехват и обработка исключений
            try
            {
                //конролируемый кож
                //работает только в случае удачного
                //выполнения программы
                Double.Parse(
                Interaction.InputBox(
                "введите действительное число",
                "число"
                )
                );
                MessageBox.Show("да это было число");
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
            MessageBox.Show("программа завершена!","завершение");
        }
    }
}
