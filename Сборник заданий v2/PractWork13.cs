using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.ModelBinding;
using System.Windows.Forms;

namespace Сборник_заданий_v2
{
    //стартовая форма приложения 
    public partial class PractWork13 : Form
    {
        private int nPoints = 1024; //число точек линии
        private double dt;          //шаг по параметру

        public PractWork13()
        {
            InitializeComponent();
            dt = 2 * Math.PI / nPoints;

            //привязка событий
            this.Load += PractWork13_Load;
            btnOK.Click += btnOK_Click;
            btnExit.Click += btnExit_Click;
            txtParam.Validating += txtParam_Validating;
        }
        //обработчик событий элементов управления
        private void PractWork13_Load(object sender, EventArgs e)
        {
            //установка начального эдемента в комбинированном стиле
            cboCurve.SelectedIndex = 0;
            //установка начального значение параметра кривой
            txtParam.Text = "2";
        }
        //выводит на форму вида выбранную линию
        private void btnOK_Click(object sender, EventArgs e)
        {
            //создание формы вида 
            var frm = new fimCurvesDraw();
            //определение индекса элементов в списке
            int index = cboCurve.SelectedIndex;
            //задание названия формы
            frm.Text = $"{cboCurve.Items[index]}.A-{txtParam.Text}";
            //выбор кривой из списка (наследуемых) классов
            double param = double.Parse(txtParam.Text);
            switch (index)
            {
                case 0: frm.aCurve = new Curve(nPoints, dt, param); break;  //улитка Паскаля

                case 1: frm.aCurve = new Curve1(nPoints, dt, param); break; //эпитохоида
            }

            frm.Show();
        }
        //закрытие приложения
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //контроль ввода параметра
        private void txtParam_Validating(object sender, CancelEventArgs e)
        {
            //если ввод правильный
            if (!double.TryParse(txtParam.Text, out _))
            {
                //перехват ошибки и блокировка неправильного ввода
                errorProvider1.SetError(txtParam, "Ошибка! Введите число!");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtParam, "");
            }
        }
    }//end class
}//end namespace
