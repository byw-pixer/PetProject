using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Сборник_заданий_v2
{
    [Serializable]
    public class PatientHistory
    {
        private string _lastName;
        private string _firstName;
        private string _middleName;
        private DateTime _birthDate;
        private string _snils;
        private bool _isMale;
        private List<Observation> _observations;

        public string LastName { get { return _lastName; } set { _lastName = value; } }
        public string FirstName { get { return _firstName; } set { _firstName = value; } }
        public string MiddleName { get { return _middleName; } set { _middleName = value; } }
        public DateTime BirthDate { get { return _birthDate; } set { _birthDate = value; } }
        public string Snils { get { return _snils; } set { _snils = value; } }
        public bool IsMale { get { return _isMale; } set { _isMale = value; } }
        public List<Observation> Observations { get { return _observations; } }

        public PatientHistory(string lastName, string firstName, string middleName, DateTime birthDate, string snils, bool isMale)
        {
            _lastName = lastName;
            _firstName = firstName;
            _middleName = middleName;
            _isMale = isMale;
            _observations = new List<Observation>();
            _birthDate = birthDate;
            _snils = snils;
        }

        // Пустой конструктор для загрузки
        public PatientHistory() =>
            _observations = new List<Observation>();

        public int GetAgeAt(DateTime date)
        {
            int age = date.Year - _birthDate.Year;
            if (_birthDate.Date > date.AddYears(-age))
                age--;
            return age;
        }

        public void AddObservation(DateTime date, double weight, double height)
        {
            int age = GetAgeAt(date);
            Observation obs = new Observation(date, weight, height, age);
            obs.CalculateRecommendations(_isMale);
            _observations.Add(obs);
        }

        /// <summary>
        /// Сохраняет историю в текстовый файл (.txt)
        /// Пол записывается как "Муж" или "Жен"
        /// </summary>
        public void SaveFile(string fullPath)
        {
            StringBuilder sb = new StringBuilder();

            // 1. Записываем заголовок (личные данные)
            // Вместо True/False пишем "Муж" или "Жен"
            string genderString = _isMale ? "Муж." : "Жен.";

            sb.AppendLine($"{LastName}|{FirstName}|{MiddleName}|{BirthDate:dd.MM.yyyy}|{Snils}|{genderString}");

            // 2. Записываем количество наблюдений
            sb.AppendLine($"Количество обследований:{Observations.Count}");

            // 3. Записываем каждое наблюдение
            foreach (var obs in Observations)
            {
                sb.AppendLine($"{obs.ObservationDate:dd.MM.yyyy HH:mm}|{obs.Weight}|{obs.Height}|{obs.Age}|{obs.RecommendedWeight}|{obs.RecommendedCalories}");
            }

            File.WriteAllText(fullPath, sb.ToString(), Encoding.UTF8);
        }

        /// <summary>
        /// Загружает историю из текстового файла (.txt)
        /// Читает "Муж" или "Жен" и преобразует в bool
        /// </summary>
        public static PatientHistory LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл {filePath} не найден.");

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            if (lines.Length < 2)
                throw new Exception("Неверный формат файла истории.");

            var history = new PatientHistory();

            // Парсим первую строку (Личные данные)
            string[] headerParts = lines[0].Split('|');
            if (headerParts.Length != 6)
                throw new Exception("Ошибка в заголовке файла (личные данные).");

            history.LastName = headerParts[0];
            history.FirstName = headerParts[1];
            history.MiddleName = headerParts[2];

            DateTime.TryParseExact(headerParts[3], "dd.MM.yyyy", null,
                System.Globalization.DateTimeStyles.None, out DateTime bd);
            history.BirthDate = bd;

            history.Snils = headerParts[4];

            // Читаем пол: если "Муж", то true, иначе false
            history.IsMale = (headerParts[5].Trim() == "Муж.");

            // Парсим наблюдения
            for (int i = 2; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line)) continue;

                string[] parts = line.Split('|');
                if (parts.Length != 6) continue;

                if (DateTime.TryParseExact(parts[0], "dd.MM.yyyy HH:mm", null,
                    System.Globalization.DateTimeStyles.None, out DateTime obsDate) &&
                    double.TryParse(parts[1], out double w) &&
                    double.TryParse(parts[2], out double h) &&
                    double.TryParse(parts[3], out double a) &&
                    double.TryParse(parts[4], out double rw) &&
                    int.TryParse(parts[5], out int rc))
                {
                    Observation obs = new Observation(obsDate, w, h, a);
                    obs.RecommendedWeight = rw;
                    obs.RecommendedCalories = rc;
                    history.Observations.Add(obs);
                }
            }

            return history;
        }

        public static void DeleteFile(string filePath) 
        {
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }
}