using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Сборник_заданий_v2
{
    /// <summary>
    /// содержит алгоритм сортировки слиянием
    /// </summary>
    class MergeSort : SortArray
    {
        public MergeSort(int[] arr) : base(arr) { caption = "Слиянием"; }

        // Запускает сортировку
        public override void Sort()
        {
            steps = 0;
            SortPart(0, data.Length - 1);
        }

        //рекурсия "разделение - сортировки - слияние"
        private void SortPart(int left, int right)
        {
            if (left < right)
            {
                int middle = (left + right) / 2;
                SortPart(left, middle);
                SortPart(middle + 1, right);
                Merge(left, middle, right);
            }
        }
        /// <summary>
        /// Слияние двух упорядоченных подмассивов
        /// </summary>
        /// <param name="left"> Левая граница первого подмассива</param>
        /// <param name="middle"> Разделитель</param>
        /// <param name="right"> Правая граница второго одмассива</param>
        private void Merge(int left, int middle, int right)
        {
            int leftSize = middle - left + 1;
            int rightSize = right - middle;

            // Создаем временные массивы
            int[] leftArray = new int[leftSize];
            int[] rightArray = new int[rightSize];

            // Копируем данные
            for (int i = 0; i < leftSize; i++)
            {
                leftArray[i] = data[left + i];
            }
            for (int j = 0; j < rightSize; j++)
            {
                rightArray[j] = data[middle + 1 + j];
            }

            int iLeft = 0, iRight = 0, iData = left;

            // Слияние с подсчетом перестановок
            while (iLeft < leftSize && iRight < rightSize)
            {
                if (leftArray[iLeft] <= rightArray[iRight])
                {
                    data[iData] = leftArray[iLeft];
                    iLeft++;
                }
                else
                {
                    data[iData] = rightArray[iRight];
                    iRight++;
                    // При перемещении элемента из правого массива образуется инверсии
                    steps += (leftSize - iLeft);
                }
                iData++;
            }

            // Копируем остатки
            while (iLeft < leftSize)
            {
                data[iData] = leftArray[iLeft];
                iLeft++;
                iData++;
            }

            while (iRight < rightSize)
            {
                data[iData] = rightArray[iRight];
                iRight++;
                iData++;
            }//end while
        }//end Merge
    }//end class
}//end namespace