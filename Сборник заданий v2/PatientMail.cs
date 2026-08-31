using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Сборник_заданий_v2
{
    [Serializable]
    class PatientMail: Patient
    {
        protected override double РекомендуемыйВес()
        {
            _ВесРекомендуемый = Math.Round(55 + 0.8 * (_Рост - 150), 2);
            return _ВесРекомендуемый;
        }

        protected override int КалорийНаДень()
        {
            _Калорий = 66 + (int)(13.6 * _Вес + 5.08 * _Рост - 6.8 * _Возраст);
            return _Калорий;
        }
    }
}
