using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Сборник_заданий_v2
{
    /// <summary>
    /// Статический класс для создания массивов разного типа
    /// </summary>
    public static class MakeArray
    {
        // генератор случайных числе
        private static Random rand = new Random();

        // Создает массив случайных чисел в диапазоне [0,999]
        public static int[] MakeRandom(int length)
        {
            int[] arr = new int[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = rand.Next(0, 1000);
            }
            return arr;
        }

        // Создает "перевернутый" массив
        public static int[] MakeBad(int lenght)
        {
            int[] arr = new int[lenght];
            for (int i = 0; i < lenght; i++)
            {
                arr[i] = lenght - i - 1;
            }
            return arr;
        }//end MakeBad
    }//end class
}//end namespace