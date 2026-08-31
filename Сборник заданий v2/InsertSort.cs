using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Сборник_заданий_v2
{
    /// <summary>
    /// содержит алгоритм сортировки вставки
    /// </summary>
    class InsertSort : SortArray
    {
        // Конструктор. Передает массив базовому классу и уставливает название алгоритма
        public InsertSort(int[] arr) : base(arr) { caption = "Вставками"; }

        // Реализация сортировки вставками
        public override void Sort()
        {
            steps = 0;
            int tmp, j;
            for (int k = 1; k < data.Length; k++)
            {
                tmp = data[k];
                j = k - 1;
                // Сдвигаем элементы, которые больше tmp, вправо
                while (j >= 0 && data[j] > tmp)
                {
                    data[j + 1] = data[j];
                    j--;
                    steps++; // каждый сдвиг считается перестановкой
                }//end while
                data[j + 1] = tmp;
            }//end for k
        }//end Sort
    }//end class
}//end namespace