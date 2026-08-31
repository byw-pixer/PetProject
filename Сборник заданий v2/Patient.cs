using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Сборник_заданий_v2
{
    [Serializable]
    //абстрактный класс "Пациент"
    public abstract class Patient
    {
        protected double _Рост, _Вес, _Возраст, _ВесРекомендуемый;
        protected int _Калорий;

        public double Рост
        {
            get { return _Рост; }
            set { _Рост = value; }
        }
        public double Вес
        {
            get { return _Вес; }
            set { _Вес = value; }
        }

        public double Возраст
        {
            get { return _Возраст; }
            set { _Возраст = value; }
        }

        public double ВесРекомендуемый
        {
            get { return _ВесРекомендуемый; }
        }

        public double ВесОтклонение
        {
            get { return Math.Round(_Вес - _ВесРекомендуемый, 2); }
        }

        public int КалорийРекомендуемых
        {
            get { return _Калорий;  }
        }

        public void Update()
        {
            _Калорий = КалорийНаДень();
            _ВесРекомендуемый = РекомендуемыйВес();
        }
        protected abstract double РекомендуемыйВес();
        protected abstract int КалорийНаДень();
    }//end class
}//end namespace