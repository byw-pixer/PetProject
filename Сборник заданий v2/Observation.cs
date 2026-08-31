using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Сборник_заданий_v2
{
    [Serializable]
    public class Observation
    {
        private DateTime _observationDate;
        private double _weight;
        private double _height;
        private double _age;
        private double _recommendedWeight;
        private int _recommendedCalories;

        public DateTime ObservationDate
        {
            get { return _observationDate; }
            set { _observationDate = value; }
        }

        public double Weight
        {
            get { return  _weight;}
            set { _weight = value; }
        }

        public double Height
        {
            get { return _height;}
            set { _height = value;}
        }

        public double Age
        {
            get { return _age;}
            set { _age = value;}
        }

        public double RecommendedWeight
        {
            get { return _recommendedWeight;}
            set { _recommendedWeight = value;}
        }



        public int RecommendedCalories
        {
            get { return _recommendedCalories;}
            set { _recommendedCalories = value;}
        }

        public Observation(DateTime date, double weight, double height, double age)
        {
            _observationDate = date;
            _weight = weight;
            _height = height;
            _age = age;
        }

        public void CalculateRecommendations(bool isMale) // ← исправлено название
        {
            Patient patient;
            if (isMale)
                patient = new PatientMail();
            else
                patient = new PatientFemail();

            patient.Рост = _height;
            patient.Вес = _weight;
            patient.Возраст = _age;
            patient.Update();

            _recommendedWeight = patient.ВесРекомендуемый;
            _recommendedCalories = patient.КалорийРекомендуемых;
        }
    }
}