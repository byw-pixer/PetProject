using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Сборник_заданий_v2
{
    public partial class fimCurvesDraw : Form
    {
        //перья для рисования прямоугольника и линии 
        public Pen gridPen, linePen;
        //исходная кривая
        public Curve aCurve;
        public fimCurvesDraw()
        {
            InitializeComponent();

            // Привязка событий
            this.Load += fimCurvesDraw_Load;
            this.Paint += fimCurvesDraw_Paint;
            this.ClientSizeChanged += fimCurvesDraw_ClientSizeChanged;
            mnuClose.Click += mnuClose_Click;
            mnuPen.Click += mnuPenColor_Click;
            mnuPenWidth1.Click += (s, e) => { linePen.Width = 1; Invalidate(); };
            mnuPenWidth2.Click += (s, e) => { linePen.Width = 2; Invalidate(); };
            mnuPenWidth3.Click += (s, e) => { linePen.Width = 3; Invalidate(); };
        }
        //инициализация перьев при запуске
        private void fimCurvesDraw_Load(object sender, EventArgs e)
        {
            gridPen = new Pen(Color.Red);
            linePen = new Pen(Color.Blue);
        }
        //перерисовка формы
        private void fimCurvesDraw_Paint(object sender, PaintEventArgs e)
        {
            //отступ прямоугольника от края формы
            int indent = menuStrip1.Height + (int)(2 * linePen.Width);
            //задание прямоугольника для рисования
            Rectangle rct = new Rectangle(indent, indent, ClientRectangle.Width - 2 * indent, ClientRectangle.Height - 2 * indent);
            //пересчет в экраные кординаты
            Point[] curvePoints = CurvePoints(rct, aCurve.Curve0);
            //простроение линии
            CurveDraw(e.Graphics, rct, curvePoints);
        }
        private void fimCurvesDraw_ClientSizeChanged(object sender, EventArgs e)
        {
            Invalidate();
        }
        //закрытие формы
        private void mnuClose_Click(object sender, EventArgs e)
        {
            Close();
        }
        //изменение цвета пера
        private void mnuPenColor_Click(object sender, EventArgs e)
        {
            //вызываем стандартное диалоговое окно "Цвет", устанавливаем его свойство цвет на текущий цвет пера
            ColorDialog clrDialog = new ColorDialog { Color = linePen.Color };
            //изменяем цвет пера и иницируем перерисовку при нажатии кнопки OK
            if (clrDialog.ShowDialog() == DialogResult.OK)
            {
                linePen.Color = clrDialog.Color;
                Invalidate();
            }
        }
        //функция-массив пересчета точке линии в экранные кординаты
        private Point[] CurvePoints(Rectangle rct, Point2D[] curveData)
        {
            int nPoints = curveData.Length - 1;
            Point[] result = new Point[nPoints + 1];
            //минимальное и максимальное значение абсциссы и ординаты
            Point2D min = MinXY(curveData);
            Point2D max = MaxXY(curveData);
            //пересчет в экранные кординаты
            for (int k = 0; k <= nPoints; k++)
            {
                result[k].X = rct.X + (int)(rct.Width / (max.X - min.X) * (curveData[k].X - min.X));
                result[k].Y = rct.Y + (int)(rct.Height / (max.Y - min.Y) * (max.Y - curveData[k].Y));
            }
            return result;
        }
        //функции вычисления минимальных и максимальных значений координат линии
        private Point2D MinXY(Point2D[] curveData)
        {
            double x = curveData[0].X, y = curveData[0].Y;
            for (int k = 1; k < curveData.Length; k++)
            {
                if (curveData[k].X < x) x = curveData[k].X;
                if (curveData[k].Y < y) y = curveData[k].Y;

            }
            return new Point2D(x, y);
        }

        private Point2D MaxXY(Point2D[] curveData)
        {
            double x = curveData[0].X, y = curveData[0].Y;
            for (int k = 1; k < curveData.Length; k++)
            {
                if (curveData[k].X > x) x = curveData[k].X;
                if (curveData[k].Y > y) y = curveData[k].Y;

            }
            return new Point2D(x, y);
        }
        //процедура построения линии
        private void CurveDraw(Graphics grf, Rectangle rct, Point[] curveP)
        {
            //задаем прямоугольник, ограничивающий линию
            rct.X -= (int)linePen.Width;
            rct.Y -= (int)linePen.Width;
            rct.Height += 2 * (int)linePen.Width;
            rct.Width += 2 * (int)linePen.Width;
            //рисуем прямоугольник, выбираем режим сглаживания и рисуем линию
            grf.DrawRectangle(gridPen, rct);
            grf.SmoothingMode = SmoothingMode.HighQuality;
            grf.DrawLines(linePen, curveP);
        }
    }
}
