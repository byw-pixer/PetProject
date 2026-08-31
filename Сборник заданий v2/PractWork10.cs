using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace Сборник_заданий_v2
{
    public partial class PractWork10 : Form
    {
        public PractWork10()
        {
            InitializeComponent();
        }
        //счетчик числа попыток
        int attempt = 1;
        //угадываемое число
        public int Number;
        //генератор случайных чисел
        public Random rnd = new Random();
        private void PractWork10_Load(object sender, EventArgs e)
        {
            this.Text = "Угадай число";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            //задаем угадываемое число
            Number = rnd.Next();
            //отображаем номер попытки и границы ввода 
            attempt = 1;
            textBoxAttempt.Text = attempt.ToString();
            textBoxUpBound.Text = int.MaxValue.ToString();
            textBoxBottonBound.Text = "0";
            textBoxInputNumber.Text = "0";
            textBoxInputNumber.Focus();
        }//end btnStart_Click

        //реакция на пользовательский ввод
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string message;
            int MyNumber = int.Parse(textBoxInputNumber.Text);
            if (MyNumber == Number)
            {
                message = "Вы угадали число!";
                MessageBox.Show(message, this.Text);
            }
            else if (MyNumber < Number)
            {
                message = "Ваше число меньше!";
                MessageBox.Show(message, MyNumber.ToString());
                textBoxBottonBound.Text = MyNumber.ToString();
                textBoxInputNumber.Focus();
            }
            //увеличиваем значение счетчика
            attempt++;
            textBoxAttempt.Text = attempt.ToString();
        }//emd btnUpdate_Click

        private void textBoxInputNumber_Validating(object sender, CancelEventArgs e)
        {
            if (uint.TryParse(textBoxInputNumber.Text, out uint MyNumber))
            {
                errorProvider1.Clear();
            }
            else
            {
                errorProvider1.SetError(this.textBoxInputNumber, "Введите положительное целое!");
                e.Cancel = true;
            }
        }//end textBoxInputNumber_Validating
    }//end class
}//end namespace
