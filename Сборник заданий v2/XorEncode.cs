using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Сборник_заданий_v2
{
    /// <summary>
    /// содержит методы используемые Xor-шифрованием
    /// </summary>
    internal class XorEncode
    {
        ///<summary>
        ///возвращает закодированную строку
        ///</summary>
        ///<param name="str"> исходная строка </param>
        ///<param name="chr"> символ-ключ </param>
        ///<returns></returns>

        public static string Encode(string str, char chr)
        {
            char[] chrArray = new char[str.Length];
            str.CopyTo(0, chrArray, 0, chrArray.Length);
            for (int k = 0; k < chrArray.Length; k++)
            {
                chrArray[k] ^= chr;
            }
            return new string(chrArray);
        }

        public static int[] Codes(string str)
        {
            int[] result = new int[str.Length];
            for (int k = 0; k < str.Length; k++)
            {
                result[k] = char.ConvertToUtf32(str, k);
            }
            return result;
        }
    }
}
