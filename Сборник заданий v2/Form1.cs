using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using Сборник_заданий_v2;

namespace Сборник_заданий_v2
{
    public partial class Form1 : Form
    {
        public Form1() =>
            InitializeComponent();

        bool drapping = false;
        Point dragCursorPoint;
        Point dragFormPoint;

        private void Form1_Load(object sender, EventArgs e)
        {
            IB_Exit.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 21, 34);
            IB_Exit.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 21, 34);
        }

        private void ToolsPanel_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
                this.WindowState = FormWindowState.Normal;
            else
                this.WindowState = FormWindowState.Maximized;
        }

        private void ToolsPanel_MouseDown(object sender, MouseEventArgs e)
        {
            drapping = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void ToolsPanel_MouseUp(object sender, MouseEventArgs e) =>
            drapping = false;

        private void ToolsPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (drapping)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        private void IB_Exit_Click(object sender, EventArgs e) =>
            Application.Exit();

        private void Form1_Resize(object sender, EventArgs e) =>
            UpdateIconBasedOnWindowState();

        private void IB_Toggle_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        private void UpdateIconBasedOnWindowState()
        {
            if (this.WindowState == FormWindowState.Normal)
                IB_Toggle.IconChar = FontAwesome.Sharp.IconChar.WindowMaximize;
            else if (this.WindowState == FormWindowState.Maximized)
                IB_Toggle.IconChar = FontAwesome.Sharp.IconChar.WindowRestore;
        }

        private void IB_WinMin_Click(object sender, EventArgs e) =>
            this.WindowState = FormWindowState.Minimized;

        private Form activeForm = null;
        private void openChicldForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelChildForm.Controls.Add(childForm);
            panelChildForm.Tag = childForm;
            childForm.Show();
            
        }

        private void PractWork9_Click(object sender, EventArgs e) =>
            openChicldForm(new PractWork9());

        private void PractWork10_Click(object sender, EventArgs e) =>
            openChicldForm(new PractWork10());

        private void PractWork11_Click(object sender, EventArgs e) =>
            openChicldForm(new PractWork11());

        private void PractWork12_Click(object sender, EventArgs e) =>
            openChicldForm(new PractWork12());

        private void PractWork13_Click(object sender, EventArgs e) =>
            openChicldForm(new PractWork13());

        private void PractWork14_Click(object sender, EventArgs e) =>
            openChicldForm(new PractWork14());

        private void PractWork15_Click(object sender, EventArgs e) =>
            openChicldForm(new PractWork15());

        private void PractWork16_Click(object sender, EventArgs e) =>
            openChicldForm(new PractWork16());

        private void PractWork17_Click(object sender, EventArgs e) =>
            openChicldForm(new PractWork17());

        private void PractWork18_Click(object sender, EventArgs e) =>
            Process.Start("\"E:\\Практические работы по C#\\Сборник заданий v2\\PractWork18\\PractWork18\\bin\\Debug\\net10.0\\PractWork18.exe\"");
    }
}