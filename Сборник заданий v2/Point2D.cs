using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Сборник_заданий_v2
{
    //вспомогательный класс "точка линии"
    public class Point2D
    {
        //закрытие переменные
        private double aX, aY;
        //конструктор
        public Point2D(double x, double y)
        {
            aX = x;
            aY = y;
        }
        //открытие свойства класса (координаты точки)
        public double X => aX;
        public double Y => aY;
    }//end class
}//end namespace
