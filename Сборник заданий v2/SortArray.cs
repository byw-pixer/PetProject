using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Сборник_заданий_v2
{
    /// <summary>
    /// абстрактный класс "сортировщик массива"
    /// </summary>
    public abstract class SortArray
    {
        protected int[] data;
        protected long steps;
        protected string caption;
        /// <summary>
        /// конструктор класса
        /// </summary>
        ///<param name="arr"> сортируем массив </param>

        public SortArray(int[] arr)
        {
            data = arr;
            steps = 0;
            caption = "Базовый";
        }
        ///<summary>
        /// сортируем массив
        /// </summary>
        public abstract void Sort();
        ///<summary>    
        /// возвращает число перестановок при сортировке
        /// </summary>
        public long Steps => steps;
        /// <summary> 
        /// возвращает название алгоритма
        /// </summary>
        public string Caption => caption;
    }
}