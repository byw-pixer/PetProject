using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;

namespace Сборник_заданий_v2
{
    /// <summary>
    /// содержит алгоритм пузырковой сортировки
    /// </summary>
    class BubbleSort : SortArray
    {
        // Конструктор. Передает массив базовому классу и уставливает название алгоритма
        public BubbleSort(int[] arr) : base(arr) { caption = "Пузырковая"; }

        // Запускает сортировку
        public override void Sort() { SortArray(); }

        // Реализация пузырьковой сортировки
        private void SortArray()
        {
            steps = 0;
            int temp;
            for (int i = 0; i < data.Length - 1; i++)
            {
                for (int j = 0; j < data.Length - i - 1; j++)
                {
                    if (data[j] > data[j + 1])
                    {
                        // Обмен элементами
                        temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                        steps++;
                    }//end if
                }//end for j
            }//end for i
        }//end SortArray
    }//end class
}//end namespace