using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//главная форма приложения
namespace Сборник_заданий_v2
{
    public partial class PractWork17 : Form
    {//инициализация полного сумматора
        public PractWork17()
        {
            InitializeComponent();
        }
        private FullAdder adder = new FullAdder();
        //обновление текста меток по входным и выходным данным сумматора
        private void DataUpdate()
        {
            //установка входных данных сумматора по свойству Checked флажков
            adder.CarryInp = this.CheckBox1.Checked;
            adder.Var1 = this.CheckBox2.Checked;
            adder.Var2 = this.CheckBox3.Checked;

            //установка текста меток входных и выходных данных
            this.Label1.Text = this.CheckBox1.Checked.ToString();
            this.Label2.Text = this.CheckBox2.Checked.ToString();
            this.Label3.Text = this.CheckBox3.Checked.ToString();
            this.Label4.Text = "Значение = " + adder.Value.ToString();
            this.Label5.Text = "Перенос = " + adder.Carry.ToString();
        }
        //обработчик события загрузки формы
        private void PractWork17_Load(object sender, EventArgs e)
        {
            //установка свойства "текст" элементов управления
            this.guna2GroupBox1.Text = "Входные данные";
            this.guna2GroupBox2.Text = "Выходные данные";
            this.CheckBox1.Text = "Перенос = ";
            this.CheckBox2.Text = "Цифра 1 = ";
            this.CheckBox3.Text = "Цифра 2 = ";

            //обновление текста меток
            DataUpdate();
        }
        //обработчик событий изменения состояния флажков (установка или сброс)
        private void CheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            DataUpdate();
        }

        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            DataUpdate();
        }

        private void CheckBox3_CheckedChanged(object sender, EventArgs e)
        {
            DataUpdate();
        }
    }
}
