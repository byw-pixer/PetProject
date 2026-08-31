using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Сборник_заданий_v2
{
    //Класс полного сумматора
    class FullAdder
    {
        //локальные переменные класса (их значение ясно их кода)
        bool aVar1, aVar2, aValue, aCarryInp, aCarryOut;
        //конструктор класса
        public FullAdder() =>
            aCarryInp = false;
        //первая складываемая цифра
        public bool Var1
        {
            set { aVar1 = value; this.Update(); }
        }
        //вторая складываемая цифра
        public bool Var2
        {
            set { aVar2 = value; this.Update(); }
        }
        //перенос из младшего разряда
        public bool CarryInp
        {
            set { aCarryInp = value; this.Update(); }
        }
        //выходные данные
        //значение в текущем разряде
        public bool Value
        {
            get { return aValue; }
        }
        //перенос в старший разряд
        public bool Carry
        {
            get {  return aCarryOut;}
        }
        //метод обновляющий выходные данные
        private void Update()
        {
            HalfAdder hlf1 = new HalfAdder(aVar1, aVar2);
            bool val = hlf1.Value;
            HalfAdder hlf2 = new HalfAdder(val, aCarryInp);
            aValue = hlf2.Value;
            aCarryOut = hlf1.Carry || hlf2.Carry;
        }//end Update
    }//end class
}//end namespace