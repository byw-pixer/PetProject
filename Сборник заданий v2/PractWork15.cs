using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.HtmlControls;
using System.Windows.Forms;

namespace Сборник_заданий_v2
{
    public partial class PractWork15 : Form
    {
        public PractWork15()
        {
            InitializeComponent();
        }
        private void PractWork15_Shown(object sender, EventArgs e)
        {
            textBoxРост.Focus();
        }
        Patient patient;
        //обработчик щелчка кнопки вычесления
        private void ButtonВычислить_Click(object sender, EventArgs e)
        {
            //создаем объект нового пациента
            if (radiobuttonMen.Checked)
                patient = new PatientMail();
            else
                patient = new PatientFemail();

            //вводим данные пациента
            InitPatient(patient);
            //отображаем рекомендации
            ViewPatientData(patient);
        }//end btn
        //метод, отображающий рекомендации на форме
        private void ViewPatientData(Patient patient)
        {
            labelКалорий.Text = patient.КалорийРекомендуемых.ToString();
            labelРекомендуемый.Text = patient.ВесРекомендуемый.ToString();
            labelВеса.Text = patient.ВесОтклонение.ToString();
            if (patient.ВесОтклонение > 0)
                labelВеса.BackColor = Color.Coral;
            else
                labelВеса.BackColor = Color.Blue;
        }
        //данные пациента
        private double Рост, Вес, Возраст;
        //инициализация данных и обновление состояния
        private void InitPatient(Patient patient)
        {
            patient.Рост = Рост;
            patient.Вес = Вес;
            patient.Возраст = Возраст;
            patient.Update();
        }

        //ввод данных пациента с контроля ввода
        private void textBoxРост_Validating( object sender, CancelEventArgs e)
        {
            InputControl(textBoxРост, e, out Рост);
        }
        private void textBoxВес_Validating(object sender, CancelEventArgs e)
        {
            InputControl(textBoxВес, e, out Вес);
        }

        private void textBoxВозвраст_Validating(object sender, CancelEventArgs e)
        {
            InputControl(textBoxВозраст, e, out Возраст);
        }

        //метод, контролирующий коректность ввода числа в текстовое поле
        private void InputControl(Guna.UI2.WinForms.Guna2TextBox textBox, CancelEventArgs e, out double result)
        {
            //если ввод верный, инициализируем переменную
            if (double.TryParse(textBox.Text, out result))
                result = double.Parse(textBox.Text);
            //иначе сообщаем об ошибке ввода и блокируем потерю фокуса полем
            else
            {
                textBox.Text = "Требуется число";
                textBox.SelectAll();
                e.Cancel = true;
            }
        }//end InputControl
        //обработка щелчка кнопки сброса
        private void ButtonСброс_Click(object sender, EventArgs e)
        {
            //очистка полей ввода и вывода
            textBoxРост.Text = "";
            textBoxВес.Text = "";
            textBoxВозраст.Text = "";
            labelРекомендуемый.Text = "";
            labelВеса.Text = "";
            labelКалорий.Text = "";
            //направляем фокус в первое поле ввода
            textBoxРост.Focus();

        }
    }

}
