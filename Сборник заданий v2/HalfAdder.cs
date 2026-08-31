using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Сборник_заданий_v2
{
    //класс получуматора 
    class HalfAdder
    {
        //локальные переменные класса
        bool val, carr;
        //конструктор
        public HalfAdder (bool var1, bool var2)
        {
            val = var1 ^ var2;
            carr = var1 && var2;
        }
        //значение
        public bool Value
        {
            get { return val; }
        }
        //перенос в старший разряд
        public bool Carry
        {
            get { return carr; }
        }
    }//end class
}//end namespace
