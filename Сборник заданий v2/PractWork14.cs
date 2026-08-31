using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 
using System.Windows.Forms;

namespace Сборник_заданий_v2
{
    public partial class PractWork14 : Form
    {
        // Поля класса
        private SortArray srt; // объект алгоритма сортировки
        private int[] arr; // сортируемый массив
        public PractWork14()
        {
            InitializeComponent();
        }
        // Создаем сортируемый массив 
        private void btnMakeArrey_Click(object sender, EventArgs e)
        {
            // Проверка на корректность введенной длины
            if (!int.TryParse(textBoxArrayLength.Text, out int length) || length <= 0)
            {
                MessageBox.Show("Введите положительное целое число в поле длины массива.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Создание массива в зависимости от выбранного типа
            if (radioButtonRandom.Checked)
                arr = MakeArray.MakeRandom(length);
            else if (radioButtonInvers.Checked)
                arr = MakeArray.MakeBad(length);
            else
            {
                MessageBox.Show("Выберите тип массива");
                return;
            }

            btnSort.Enabled = true;  // после создания массива сортировки
        }
        // Сортируем массив и выводим информацию в MassageBox
        private void btnSort_Click(object sender, EventArgs e)
        {
            if (arr == null)
            {
                MessageBox.Show("Сначала создайте массив.");
                return;
            }

            // Выбор алгоритма сортировки
            if (radioButtonMerge.Checked)
                srt = new MergeSort(arr);
            else if (radioButtonInsert.Checked)
                srt = new InsertSort(arr);
            else if (radioButtonBubble.Checked)
                srt = new BubbleSort(arr);
            else
            {
                MessageBox.Show("Выберите алгоритм сортировки.");
                return;
            }

            // Выполнение сортировки
            srt.Sort();

            // Формирование отчета
            string msg = "Алгоритм сортировки - " + srt.Caption +
                         "\nДлина массива =" + arr.Length.ToString() +
                         "\nЧисло перестановок = " + srt.Steps.ToString();

            MessageBox.Show(msg);
        }//end btnSort
    }//end class
}//end namespace