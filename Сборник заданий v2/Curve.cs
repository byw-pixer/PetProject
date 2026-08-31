using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Сборник_заданий_v2
{
    //базовый класс "линия"
    public class Curve
    {
        protected int aPoints;   //число точек линии
        protected double at;     //шаг по параметру
        protected double aParam; //параметр свойства линий
        //конструктор класса
        public Curve(int nPoints, double dt, double param)
        {
            aPoints = nPoints;
            at = dt;
            aParam = param;
        }
        //защищенная переопределяемая в классах-наследниках функция, * для вычисления координат точки линии(улитка Паскаля)
        protected virtual Point2D CurvePoint(double t)
        {
            double x = (1 + aParam * Math.Cos(t)) * Math.Cos(t);
            double y = (1 + aParam * Math.Cos(t)) * Math.Sin(t);
            return new Point2D(x, y);
        }
        //закрытие функции, возвращающая массив точек линии
        private Point2D[] CurvePointsD(int nPoints, double dt)
        {
            Point2D[] result = new Point2D[nPoints + 1];
            for (int k = 0; k <= nPoints; k++)
                result[k] = CurvePoint(k * dt);
            return result;
        }
        //открытое свойство "массив точек линии"
        public Point2D[] Curve0 => CurvePointsD(aPoints, at);
    }//end class
}//end namespace