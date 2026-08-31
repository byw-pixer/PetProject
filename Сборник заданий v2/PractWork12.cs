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

namespace Сборник_заданий_v2
{
    public partial class PractWork12 : Form
    {
        //Две переменные для хранения введенных чисел
        private int Var1, Var2;
        //Перечисление для обозначения выбранной операции (сложение, вычитание и т.д.)
        private enum Operation
        {
            Add,       // Сложение
            Subtract,  // Вычитание
            Multiply,  // Умножение 
            Divide     // Деление
        }
        // Текущая выбранная операция, по умолчанию сложение
        private Operation adperation = Operation.Add;
        //Объект для отображения ошибок ввода пользователю
        private ErrorProvider Err = new ErrorProvider();
        public PractWork12()
        {
            InitializeComponent(); //Стандартная инициализация формы
            // Привязка методов, которые вызываются при вводе текста и нажатии на кнопки
            textBoxVar1.Validating += textBoxVar1_Validating;
            textBoxVar1.Validated += textBoxVar1_Validated;
            TextBoxVar2.Validating += textBoxVar2_Validating;
            TextBoxVar2.Validated += textBoxVar2_Validated;

            radioButtonAdd.Click += radioButtonAdd_Click;
            radioButtonSub.Click += radioButtonSub_Click;
            radioButtonMult.Click += radioButtonMult_Click;
            radioButtonDiv.Click += radioButtonDiv_Click;
            buttonCalc.Click += buttonCalc_Click;
            //Настройка для ErrorProvider показа ошибок
            Err.BlinkStyle = ErrorBlinkStyle.NeverBlink; // Без мигания
            Err.ContainerControl = this; // Контроллер - текущая форма
        }
        // Метод для представления числа в виде строки с двоичным представлением
        private string BitRepresent(int intVar)
        {
            // Перевод числа в строку из 32 символов (бит), добавление нулей слева
            string StrVar = Convert.ToString(intVar, 2).PadLeft(32, '0');
            // Формирование строки для красивого отображения блоками по 4 бита
            string result = StrVar.Substring(0, 4);
            for (int k = 1; k < 8; k++)
            {
                result += " - " + StrVar.Substring(4 * k, 4);
            }
            return result;
        }
        // Метод, который выполняет выбранную арифметическую операцию
        private string CalcResult(int Var1, int Var2, Operation aboperation)
        {
            string Overflow = "Результат за границами допустимых значений!";
            // В зависимости от выбранной операции:
            switch (aboperation)
            {
                case Operation.Add:
                    try
                    {
                        checked // Проверка на переполнение
                        {
                            return BitRepresent(Var1 + Var2); // Возвращаем результат в битовом виде
                        }
                    }
                    catch (OverflowException)
                    {
                        return Overflow;
                    }
                case Operation.Subtract:
                    try
                    { checked { return BitRepresent(Var1 - Var2); } }

                    catch (OverflowException)
                    { return Overflow; }
                case Operation.Multiply:
                    try
                    {
                        checked
                        {
                            return BitRepresent(Var1 * Var2);
                        }
                    }
                    catch (OverflowException)
                    {
                        return Overflow;
                    }
                case Operation.Divide:
                    try
                    {
                        return BitRepresent(Var1 / Var2); // Деление без проверки на переполнение
                    }
                    catch (DivideByZeroException)
                    { return "Деление на ноль!"; }
                    ;
                default:
                    return "";
            }
        }
        // Метод для проверки правильности ввода числа пользователя
        private int IntInputControl(Guna.UI2.WinForms.Guna2TextBox ctl, ErrorProvider err, CancelEventArgs e)
        {
            try
            {
                int Var = int.Parse(ctl.Text); //Преобразуем текст в число
                err.SetError(ctl, ""); // Убираем ошибку
                return Var; // Возвращаем число
            }
            catch (OverflowException)
            {
                err.SetError(ctl, "Число за границами допустимых значений");
                e.Cancel = true; // Отмена ввода
            }
            catch (Exception)
            {
                err.SetError(ctl, "Неверный ввод!");
                e.Cancel = true;
            }
            return 0;
        }
        // Обработчики событий для первого текстбокса 
        private void textBoxVar1_Validating(object sender, CancelEventArgs e)
        {
            Var1 = IntInputControl(textBoxVar1, Err, e); // Проверка ввода 
        }
        private void textBoxVar1_Validated(object sender, EventArgs e)
        {
            labelVar1.Text = BitRepresent(Var1); // Отображение числа в битах
            labelResult.Text = ""; // Очищаем результат
        }
        // Анологично для второго текстбокса
        private void textBoxVar2_Validating(object sender, CancelEventArgs e)
        {
            Var2 = IntInputControl( TextBoxVar2, Err, e);
        }

        private void textBoxVar2_Validated(object sender, EventArgs e)
        {
            labelVar2.Text = BitRepresent(Var2);
            labelResult.Text = "";
        }
        // Обработчики событий нажатия на радиокнопки (выбор операции)
        private void radioButtonAdd_Click(object sender, EventArgs e)
        {
            adperation = Operation.Add;
            label1.Text = "Слагаемое"; // Меняем названия меток
            label2.Text = "Слагаемое";
            label3.Text = "Сумма";
            labelResult.Text = ""; // Очищаем результат 
        }

        private void radioButtonSub_Click(object sender, EventArgs e)
        {
            adperation = Operation.Subtract;
            label1.Text = "Уменьшаемое";
            label2.Text = "Вычитаемое";
            label3.Text = "Разность";
            labelResult.Text = "";
        }

        private void radioButtonMult_Click(object sender, EventArgs e)
        {
            adperation = Operation.Multiply;
            label1.Text = "Множитель";
            label2.Text = "Множитель";
            label3.Text = "Произведение";
            labelResult.Text = "";
        }

        private void radioButtonDiv_Click(object sender, EventArgs e)
        {
            adperation = Operation.Divide;
            label1.Text = "Делимое";
            label2.Text = "Делитель";
            label3.Text = "Частное";
            labelResult.Text = "";
        }
        // Обработчик кнопки "Вычислить"
        private void buttonCalc_Click(object sender, EventArgs e)
        {
            labelResult.Text = CalcResult(Var1, Var2, adperation); // Вызываем метод вычисления и выводим результат
        }
    }//end class
}//end namespace
