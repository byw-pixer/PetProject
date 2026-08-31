using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Сборник_заданий_v2
{
    public partial class PractWork11 : Form
    {
        public PractWork11()
        {
            InitializeComponent();
        }

        private void PractWork11_Load(object sender, EventArgs e)
        {
            this.buttonDecode.Enabled = false;
        }

        private void buttonCode_Click(object sender, EventArgs e)
        {
            if (textBoxKey.Text == "")
            {
                MessageBox.Show("Введите ключ!");
            }
            else
            {
                ViewCodedText();
            }
        }
        private void buttonDecode_Click(object sender, EventArgs e)
        {
            ViewDecodedText();
        }
        ///<summary>
        ///показывает зашифрованный текст в текстовом поле
        ///</summary>

        private void ViewCodedText()
        {
            if (textBoxOpenText.Text == "")
            {
                MessageBox.Show("Введите шифруемый текст");
                textBoxOpenText.Focus();
            }
            else
            {
                DoCodedText();
                KeyVerify();
            }
        }
        ///<summary>
        ///показывает декодированный текст в текстовом поле
        /// </summary>
        private void ViewDecodedText()
        {
            textBoxOpenText.Text = textBoxCodedText.Text;
            textBoxCodedText.Text = "";
            DoCodedText();
        }
        private string ViewCodes(string openText, string codedText)
        {
            int[] openCodes = XorEncode.Codes(openText);
            int[] codedCodes = XorEncode.Codes(codedText);
            string str = "Коды символов\n" + "In\t" + "Out\n";
            for (int k = 0; k < openCodes.Length; k++)
            {
                str += openCodes[k].ToString() + "\t" + codedCodes[k].ToString() + "\n";
            }
            return str;
        }
        ///<summary>
        ///шифрует текст и выводит зашифрованный текст в другое текстовое поле
        /// </summary>
        private void DoCodedText()
        {
            string openText = textBoxOpenText.Text;
            char key = char.Parse(textBoxKey.Text);
            string codedText = XorEncode.Encode(openText, key);
            if (chekBoxViewUtfCodes.Checked)
            {
                MessageBox.Show(ViewCodes(openText, codedText));
            }
            textBoxCodedText.Text = codedText;
        }
        ///<summary>
        ///проверяет допустимость ключа шифрования
        /// </summary>
        private void KeyVerify()
        {
            if (textBoxOpenText.Text.Length != textBoxCodedText.Text.Length)
            {
                MessageBox.Show("Измените ключ!");
                textBoxKey.Focus();
                textBoxKey.SelectAll();
                textBoxCodedText.Text = "";
            }
            else
            {
                this.buttonDecode.Enabled = true;
            }
            ///<summary>
            ///возвращает Utf32-коды исходной и зашифрованной строк
            /// </summary>
            /// <param name="openText">открытый текст </param>
            /// <param name="codedText">зашифрованный текст </param>
            /// <returns></returns>
        }
    }
}
