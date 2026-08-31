using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Сборник_заданий_v2
{
    //Главная форма приложения shapes
    public partial class PractWork9 : Form
    {
        //закрытая переменная названия формы
        private string shapeName;
        public PractWork9()
        {
            InitializeComponent();
            this.Load += PractWork9_Load;
            this.Paint += PractWork9_Paint;

            ComboBox1 = new Guna.UI2.WinForms.Guna2ComboBox(); 
            ComboBox1.Items.AddRange(new string[]
            {"Многоугольник",
             "Ромб",
             "Эллипс",
             "Залитый многоугольник",
             "Залитый ромб",
             "Залитый эллипс"});
            ComboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            ComboBox1.Dock = DockStyle.Bottom;
            ComboBox1.FillColor = Color.FromArgb(52, 52, 52);
            ComboBox1.ForeColor = Color.FromArgb(255,255,255);

            this.Controls.Add(ComboBox1);
        }

        private void PractWork9_Load(object sender, EventArgs e)
        {
            this.ClientSize = new Size(754, 506);
            this.Text = "Простые фигуры";
        }
        private void ShapeDraw(Graphics g, Rectangle rct, string shapeName)
        {
            //создаем кисть и перо 
            using (Pen aPen = new Pen(Color.Blue, 3))
            using (SolidBrush aBrush = new SolidBrush(Color.Goldenrod))
            {
                //создаем массив вершин многоугольника
                Point[] vertexP =
                {
                    new Point(rct.Left, rct.Top),
                    new Point(rct.Left + rct.Width / 2, rct.Top + rct.Height / 2),
                    new Point(rct.Right + rct.Top),
                    new Point(rct.Left + rct.Width / 2, rct.Bottom),
                };
                //создаем массив вершин ромба
                Point[] vertexR =
                {
                    new Point(rct.Left + rct.Width / 2, rct.Top),
                    new Point(rct.Right, rct.Top + rct.Height / 2),
                    new Point(rct.Left + rct.Width / 2, rct.Bottom),
                    new Point(rct.Left, rct.Top + rct.Height / 2),
                };
                //выбор фигуры вызовом соответствующего метода рисования 
                switch (shapeName)
                {
                    case "Многоугольник":
                        g.DrawPolygon(aPen, vertexP);
                        break;
                    case "Ромб":
                        g.DrawPolygon(aPen, vertexR);
                        break;
                    case "Эллипс":
                        g.DrawEllipse(aPen, rct);
                        break;
                    case "Залитый многоугольник":
                        g.FillPolygon(aBrush, vertexP);
                        break;
                    case "Залитый ромб":
                        g.FillPolygon(aBrush, vertexR);
                        break;
                    case "Залитый эллипс":
                        g.FillEllipse(aBrush, rct);
                        break;
                }
            }
        }
        //фиксация имени фигуры и инициализация перерисовки щелчком на элементе списка
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            shapeName = ComboBox1.SelectedItem.ToString();
            this.Invalidate(); //перерисовка формы
        }
        //обработчик события Paint
        private void PractWork9_Paint(object sender, PaintEventArgs e)
        {
            //задаем прямоугольник, внутри которого рисуем фигуры
            int indent = ComboBox1.Height * 2;
            int wight = this.ClientRectangle.Width - 2 * indent;
            int height = this.ClientRectangle.Height - 2 * indent;
            Rectangle rct = new Rectangle(indent, indent, wight, height);

            //вызываем метод рисования фигуры
            ShapeDraw(e.Graphics, rct, shapeName);
        }
    }
}