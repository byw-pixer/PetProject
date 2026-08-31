using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Сборник_заданий_v2
{
    [Serializable]
    class PatientFemail : Patient
    {
        protected override double РекомендуемыйВес()
        {
            _ВесРекомендуемый = Math.Round(50 + 0.8 * (_Рост - 150), 2);
            return _ВесРекомендуемый;
        }

        protected override int КалорийНаДень()
        {
            _Калорий = 655 + (int)(9.5 * _Вес + 1.9 * _Рост - 4.7 * _Возраст);
            return _Калорий;
        }
    }
}
