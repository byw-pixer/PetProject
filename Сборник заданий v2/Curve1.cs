using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Сборник_заданий_v2;

namespace Сборник_заданий_v2
{
    //производный класс-наследник (другая линия)
    public class Curve1 : Curve
    {
        //ссылка на базовый класс 
        //конструктор (наследуется от базового класса) 
        public Curve1(int nPoints, double dt, double pram)
            : base(nPoints, dt, pram)
        { }

        //переопределенная функция вычисления координат точки линии (эпитрохоида)
        protected override Point2D CurvePoint(double t)
        {
            double x = (1 + aParam * Math.Cos(t)) - Math.Cos((1 + aParam) * t);
            double y = (1 + aParam * Math.Sin(t)) - Math.Sin((1 + aParam) * t);
            return new Point2D(x, y);
        }
    }//end class 
}//end namespace
