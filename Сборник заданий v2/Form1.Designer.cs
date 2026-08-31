namespace Сборник_заданий_v2
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.ToolsPanel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.IB_WinMin = new FontAwesome.Sharp.IconButton();
            this.IB_Toggle = new FontAwesome.Sharp.IconButton();
            this.IB_Exit = new FontAwesome.Sharp.IconButton();
            this.panelChildForm = new System.Windows.Forms.Panel();
            this.PractWork12 = new FontAwesome.Sharp.IconButton();
            this.PractWork18 = new FontAwesome.Sharp.IconButton();
            this.PractWork14 = new FontAwesome.Sharp.IconButton();
            this.PractWork17 = new FontAwesome.Sharp.IconButton();
            this.PractWork15 = new FontAwesome.Sharp.IconButton();
            this.PractWork13 = new FontAwesome.Sharp.IconButton();
            this.PractWork11 = new FontAwesome.Sharp.IconButton();
            this.PractWork9 = new FontAwesome.Sharp.IconButton();
            this.PractWork10 = new FontAwesome.Sharp.IconButton();
            this.PractWork16 = new FontAwesome.Sharp.IconButton();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.MessageDialog = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.ToolsPanel.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // ToolsPanel
            // 
            this.ToolsPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(50)))));
            this.ToolsPanel.Controls.Add(this.label1);
            this.ToolsPanel.Controls.Add(this.IB_WinMin);
            this.ToolsPanel.Controls.Add(this.IB_Toggle);
            this.ToolsPanel.Controls.Add(this.IB_Exit);
            this.ToolsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.ToolsPanel.Location = new System.Drawing.Point(0, 0);
            this.ToolsPanel.Name = "ToolsPanel";
            this.ToolsPanel.Size = new System.Drawing.Size(954, 36);
            this.ToolsPanel.TabIndex = 0;
            this.ToolsPanel.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.ToolsPanel_MouseDoubleClick);
            this.ToolsPanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ToolsPanel_MouseDown);
            this.ToolsPanel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ToolsPanel_MouseMove);
            this.ToolsPanel.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ToolsPanel_MouseUp);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(3, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Сборник заданий v2";
            // 
            // IB_WinMin
            // 
            this.IB_WinMin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(50)))));
            this.IB_WinMin.Dock = System.Windows.Forms.DockStyle.Right;
            this.IB_WinMin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.IB_WinMin.IconChar = FontAwesome.Sharp.IconChar.WindowMinimize;
            this.IB_WinMin.IconColor = System.Drawing.Color.White;
            this.IB_WinMin.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.IB_WinMin.IconSize = 24;
            this.IB_WinMin.Location = new System.Drawing.Point(780, 0);
            this.IB_WinMin.Name = "IB_WinMin";
            this.IB_WinMin.Size = new System.Drawing.Size(58, 36);
            this.IB_WinMin.TabIndex = 2;
            this.IB_WinMin.UseVisualStyleBackColor = false;
            this.IB_WinMin.Click += new System.EventHandler(this.IB_WinMin_Click);
            // 
            // IB_Toggle
            // 
            this.IB_Toggle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(50)))));
            this.IB_Toggle.Dock = System.Windows.Forms.DockStyle.Right;
            this.IB_Toggle.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.IB_Toggle.IconChar = FontAwesome.Sharp.IconChar.WindowMaximize;
            this.IB_Toggle.IconColor = System.Drawing.Color.White;
            this.IB_Toggle.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.IB_Toggle.IconSize = 24;
            this.IB_Toggle.Location = new System.Drawing.Point(838, 0);
            this.IB_Toggle.Name = "IB_Toggle";
            this.IB_Toggle.Size = new System.Drawing.Size(58, 36);
            this.IB_Toggle.TabIndex = 1;
            this.IB_Toggle.UseVisualStyleBackColor = false;
            this.IB_Toggle.Click += new System.EventHandler(this.IB_Toggle_Click);
            // 
            // IB_Exit
            // 
            this.IB_Exit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(50)))));
            this.IB_Exit.Dock = System.Windows.Forms.DockStyle.Right;
            this.IB_Exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.IB_Exit.IconChar = FontAwesome.Sharp.IconChar.CircleXmark;
            this.IB_Exit.IconColor = System.Drawing.Color.White;
            this.IB_Exit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.IB_Exit.IconSize = 24;
            this.IB_Exit.Location = new System.Drawing.Point(896, 0);
            this.IB_Exit.Name = "IB_Exit";
            this.IB_Exit.Size = new System.Drawing.Size(58, 36);
            this.IB_Exit.TabIndex = 0;
            this.IB_Exit.UseVisualStyleBackColor = false;
            this.IB_Exit.Click += new System.EventHandler(this.IB_Exit_Click);
            // 
            // panelChildForm
            // 
            this.panelChildForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.panelChildForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChildForm.Location = new System.Drawing.Point(200, 36);
            this.panelChildForm.Name = "panelChildForm";
            this.panelChildForm.Size = new System.Drawing.Size(754, 506);
            this.panelChildForm.TabIndex = 2;
            // 
            // PractWork12
            // 
            this.PractWork12.Dock = System.Windows.Forms.DockStyle.Top;
            this.PractWork12.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.PractWork12.ForeColor = System.Drawing.Color.White;
            this.PractWork12.IconChar = FontAwesome.Sharp.IconChar.None;
            this.PractWork12.IconColor = System.Drawing.Color.Black;
            this.PractWork12.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.PractWork12.Location = new System.Drawing.Point(0, 126);
            this.PractWork12.Name = "PractWork12";
            this.PractWork12.Size = new System.Drawing.Size(200, 42);
            this.PractWork12.TabIndex = 9;
            this.PractWork12.Text = "Практ. Работа №12";
            this.PractWork12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PractWork12.UseVisualStyleBackColor = true;
            this.PractWork12.Click += new System.EventHandler(this.PractWork12_Click);
            // 
            // PractWork18
            // 
            this.PractWork18.Dock = System.Windows.Forms.DockStyle.Top;
            this.PractWork18.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.PractWork18.ForeColor = System.Drawing.Color.White;
            this.PractWork18.IconChar = FontAwesome.Sharp.IconChar.None;
            this.PractWork18.IconColor = System.Drawing.Color.Black;
            this.PractWork18.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.PractWork18.Location = new System.Drawing.Point(0, 378);
            this.PractWork18.Name = "PractWork18";
            this.PractWork18.Size = new System.Drawing.Size(200, 42);
            this.PractWork18.TabIndex = 0;
            this.PractWork18.Text = "Практ. Работа №18";
            this.PractWork18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PractWork18.UseVisualStyleBackColor = true;
            this.PractWork18.Click += new System.EventHandler(this.PractWork18_Click);
            // 
            // PractWork14
            // 
            this.PractWork14.Dock = System.Windows.Forms.DockStyle.Top;
            this.PractWork14.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.PractWork14.ForeColor = System.Drawing.Color.White;
            this.PractWork14.IconChar = FontAwesome.Sharp.IconChar.None;
            this.PractWork14.IconColor = System.Drawing.Color.Black;
            this.PractWork14.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.PractWork14.Location = new System.Drawing.Point(0, 210);
            this.PractWork14.Name = "PractWork14";
            this.PractWork14.Size = new System.Drawing.Size(200, 42);
            this.PractWork14.TabIndex = 3;
            this.PractWork14.Text = "Практ. Работа №14";
            this.PractWork14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PractWork14.UseVisualStyleBackColor = true;
            this.PractWork14.Click += new System.EventHandler(this.PractWork14_Click);
            // 
            // PractWork17
            // 
            this.PractWork17.Dock = System.Windows.Forms.DockStyle.Top;
            this.PractWork17.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.PractWork17.ForeColor = System.Drawing.Color.White;
            this.PractWork17.IconChar = FontAwesome.Sharp.IconChar.None;
            this.PractWork17.IconColor = System.Drawing.Color.Black;
            this.PractWork17.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.PractWork17.Location = new System.Drawing.Point(0, 336);
            this.PractWork17.Name = "PractWork17";
            this.PractWork17.Size = new System.Drawing.Size(200, 42);
            this.PractWork17.TabIndex = 8;
            this.PractWork17.Text = "Практ. Работа №17";
            this.PractWork17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PractWork17.UseVisualStyleBackColor = true;
            this.PractWork17.Click += new System.EventHandler(this.PractWork17_Click);
            // 
            // PractWork15
            // 
            this.PractWork15.Dock = System.Windows.Forms.DockStyle.Top;
            this.PractWork15.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.PractWork15.ForeColor = System.Drawing.Color.White;
            this.PractWork15.IconChar = FontAwesome.Sharp.IconChar.None;
            this.PractWork15.IconColor = System.Drawing.Color.Black;
            this.PractWork15.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.PractWork15.Location = new System.Drawing.Point(0, 252);
            this.PractWork15.Name = "PractWork15";
            this.PractWork15.Size = new System.Drawing.Size(200, 42);
            this.PractWork15.TabIndex = 2;
            this.PractWork15.Text = "Практ. Работа №15";
            this.PractWork15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PractWork15.UseVisualStyleBackColor = true;
            this.PractWork15.Click += new System.EventHandler(this.PractWork15_Click);
            // 
            // PractWork13
            // 
            this.PractWork13.Dock = System.Windows.Forms.DockStyle.Top;
            this.PractWork13.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.PractWork13.ForeColor = System.Drawing.Color.White;
            this.PractWork13.IconChar = FontAwesome.Sharp.IconChar.None;
            this.PractWork13.IconColor = System.Drawing.Color.Black;
            this.PractWork13.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.PractWork13.Location = new System.Drawing.Point(0, 168);
            this.PractWork13.Name = "PractWork13";
            this.PractWork13.Size = new System.Drawing.Size(200, 42);
            this.PractWork13.TabIndex = 4;
            this.PractWork13.Text = "Практ. Работа №13";
            this.PractWork13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PractWork13.UseVisualStyleBackColor = true;
            this.PractWork13.Click += new System.EventHandler(this.PractWork13_Click);
            // 
            // PractWork11
            // 
            this.PractWork11.Dock = System.Windows.Forms.DockStyle.Top;
            this.PractWork11.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.PractWork11.ForeColor = System.Drawing.Color.White;
            this.PractWork11.IconChar = FontAwesome.Sharp.IconChar.None;
            this.PractWork11.IconColor = System.Drawing.Color.Black;
            this.PractWork11.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.PractWork11.Location = new System.Drawing.Point(0, 84);
            this.PractWork11.Name = "PractWork11";
            this.PractWork11.Size = new System.Drawing.Size(200, 42);
            this.PractWork11.TabIndex = 7;
            this.PractWork11.Text = "Практ. Работа №11";
            this.PractWork11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PractWork11.UseVisualStyleBackColor = true;
            this.PractWork11.Click += new System.EventHandler(this.PractWork11_Click);
            // 
            // PractWork9
            // 
            this.PractWork9.Dock = System.Windows.Forms.DockStyle.Top;
            this.PractWork9.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.PractWork9.ForeColor = System.Drawing.Color.White;
            this.PractWork9.IconChar = FontAwesome.Sharp.IconChar.None;
            this.PractWork9.IconColor = System.Drawing.Color.Black;
            this.PractWork9.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.PractWork9.Location = new System.Drawing.Point(0, 0);
            this.PractWork9.Name = "PractWork9";
            this.PractWork9.Size = new System.Drawing.Size(200, 42);
            this.PractWork9.TabIndex = 1;
            this.PractWork9.Text = "Практ. Работа №9";
            this.PractWork9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PractWork9.UseVisualStyleBackColor = true;
            this.PractWork9.Click += new System.EventHandler(this.PractWork9_Click);
            // 
            // PractWork10
            // 
            this.PractWork10.Dock = System.Windows.Forms.DockStyle.Top;
            this.PractWork10.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.PractWork10.ForeColor = System.Drawing.Color.White;
            this.PractWork10.IconChar = FontAwesome.Sharp.IconChar.None;
            this.PractWork10.IconColor = System.Drawing.Color.Black;
            this.PractWork10.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.PractWork10.Location = new System.Drawing.Point(0, 42);
            this.PractWork10.Name = "PractWork10";
            this.PractWork10.Size = new System.Drawing.Size(200, 42);
            this.PractWork10.TabIndex = 5;
            this.PractWork10.Text = "Практ. Работа №10";
            this.PractWork10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PractWork10.UseVisualStyleBackColor = true;
            this.PractWork10.Click += new System.EventHandler(this.PractWork10_Click);
            // 
            // PractWork16
            // 
            this.PractWork16.Dock = System.Windows.Forms.DockStyle.Top;
            this.PractWork16.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.PractWork16.ForeColor = System.Drawing.Color.White;
            this.PractWork16.IconChar = FontAwesome.Sharp.IconChar.None;
            this.PractWork16.IconColor = System.Drawing.Color.Black;
            this.PractWork16.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.PractWork16.Location = new System.Drawing.Point(0, 294);
            this.PractWork16.Name = "PractWork16";
            this.PractWork16.Size = new System.Drawing.Size(200, 42);
            this.PractWork16.TabIndex = 6;
            this.PractWork16.Text = "Практ. Работа №16";
            this.PractWork16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PractWork16.UseVisualStyleBackColor = true;
            this.PractWork16.Click += new System.EventHandler(this.PractWork16_Click);
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(50)))));
            this.guna2Panel2.Controls.Add(this.PractWork18);
            this.guna2Panel2.Controls.Add(this.PractWork17);
            this.guna2Panel2.Controls.Add(this.PractWork16);
            this.guna2Panel2.Controls.Add(this.PractWork15);
            this.guna2Panel2.Controls.Add(this.PractWork14);
            this.guna2Panel2.Controls.Add(this.PractWork13);
            this.guna2Panel2.Controls.Add(this.PractWork12);
            this.guna2Panel2.Controls.Add(this.PractWork11);
            this.guna2Panel2.Controls.Add(this.PractWork10);
            this.guna2Panel2.Controls.Add(this.PractWork9);
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.guna2Panel2.Location = new System.Drawing.Point(0, 36);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(200, 506);
            this.guna2Panel2.TabIndex = 19;
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.AnimateWindow = true;
            this.guna2BorderlessForm1.AnimationType = Guna.UI2.WinForms.Guna2BorderlessForm.AnimateWindowType.AW_CENTER;
            this.guna2BorderlessForm1.BorderRadius = 10;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // MessageDialog
            // 
            this.MessageDialog.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            this.MessageDialog.Caption = "Заглушка";
            this.MessageDialog.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
            this.MessageDialog.Parent = this;
            this.MessageDialog.Style = Guna.UI2.WinForms.MessageDialogStyle.Dark;
            this.MessageDialog.Text = "Тут пока ничего нет";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(954, 542);
            this.Controls.Add(this.panelChildForm);
            this.Controls.Add(this.guna2Panel2);
            this.Controls.Add(this.ToolsPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.ToolsPanel.ResumeLayout(false);
            this.ToolsPanel.PerformLayout();
            this.guna2Panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel ToolsPanel;
        private System.Windows.Forms.Panel panelChildForm;
        private FontAwesome.Sharp.IconButton IB_Exit;
        private FontAwesome.Sharp.IconButton IB_WinMin;
        private FontAwesome.Sharp.IconButton IB_Toggle;
        private System.Windows.Forms.Label label1;
        private FontAwesome.Sharp.IconButton PractWork12;
        private FontAwesome.Sharp.IconButton PractWork18;
        private FontAwesome.Sharp.IconButton PractWork14;
        private FontAwesome.Sharp.IconButton PractWork17;
        private FontAwesome.Sharp.IconButton PractWork15;
        private FontAwesome.Sharp.IconButton PractWork13;
        private FontAwesome.Sharp.IconButton PractWork11;
        private FontAwesome.Sharp.IconButton PractWork9;
        private FontAwesome.Sharp.IconButton PractWork10;
        private FontAwesome.Sharp.IconButton PractWork16;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2MessageDialog MessageDialog;
    }
}

