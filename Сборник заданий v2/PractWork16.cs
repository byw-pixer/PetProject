using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Сборник_заданий_v2
{
    public partial class PractWork16 : Form
    {
        private PatientHistory currentHistory;
        private string currentFilePath;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;

        public PractWork16()
        {
            InitializeComponent();
            InitializeDialogs();
            UpdateStatus("Готов к работе. Создайте новую или откройте существующую историю");
            SetControlsEnabled(false);
        }

        private void InitializeDialogs()
        {
            // ИЗМЕНЕНО: Фильтр теперь для .txt файлов
            openFileDialog = new OpenFileDialog
            {
                Filter = "Текстовые файлы истории (*.txt)|*.txt|Все файлы (*.*)|*.*",
                Title = "Открыть историю пациента",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
            saveFileDialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы истории (*.txt)|*.txt",
                Title = "Сохранить историю пациента",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };
        }

        private void UpdateStatus(string message)
        {
            toolStripStatusLabel1.Text = message;
        }

        private void SetControlsEnabled(bool enabled)
        {
            txtLastName.Enabled = enabled && currentFilePath == null;
            txtFirstName.Enabled = enabled && currentFilePath == null;
            txtMiddleName.Enabled = enabled && currentFilePath == null;
            mtxtBirthDate.Enabled = enabled && currentFilePath == null;
            txtSnils.Enabled = enabled && currentFilePath == null;
            radioMale.Enabled = enabled && currentFilePath == null;
            radioFemale.Enabled = enabled && currentFilePath == null;

            gbObservation.Enabled = enabled;
            btnAddObservation.Enabled = enabled;
            dgvObservations.Enabled = enabled;
            btnSaveHistory.Enabled = enabled;
            btnDeleteHistory.Enabled = enabled && currentFilePath != null;
            btnCloseHistory.Enabled = enabled;
        }

        private void DisplayCurrentHistory()
        {
            if (currentHistory == null) return;

            txtLastName.Text = currentHistory.LastName;
            txtFirstName.Text = currentHistory.FirstName;
            txtMiddleName.Text = currentHistory.MiddleName;
            mtxtBirthDate.Text = currentHistory.BirthDate.ToString("dd.MM.yyyy");
            txtSnils.Text = currentHistory.Snils;
            radioMale.Checked = currentHistory.IsMale;
            radioFemale.Checked = !currentHistory.IsMale;

            dgvObservations.Rows.Clear();
            foreach (Observation obs in currentHistory.Observations)
            {
                dgvObservations.Rows.Add(
                    obs.ObservationDate.ToString("dd.MM.yyyy HH:mm"),
                    obs.Weight,
                    obs.Height,
                    obs.Age,
                    obs.RecommendedWeight,
                    obs.RecommendedCalories
                );
            }
        }

        private void ClearForm()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtMiddleName.Clear();
            mtxtBirthDate.Text = "";
            txtSnils.Clear();
            radioFemale.Checked = false;
            radioMale.Checked = true;
            dgvObservations.Rows.Clear();
            dtpObservationDate.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            txtWeight.Clear();
            txtHeight.Clear();
        }

        private bool ValidatePatientData()
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtSnils.Text))
            {
                MessageBox.Show("Заполните фамилию, имя и СНИЛС пациента.", "Недостаточно данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private PatientHistory CreateHistoryFromForm()
        {
            DateTime.TryParseExact(mtxtBirthDate.Text, "dd.MM.yyyy", null,
                System.Globalization.DateTimeStyles.None, out DateTime bd);
            if (bd == default) bd = DateTime.Today;

            string snils = txtSnils.Text.Replace("-", "").Replace(" ", "").Trim();
            return new PatientHistory(
                txtLastName.Text.Trim(), txtFirstName.Text.Trim(), txtMiddleName.Text.Trim(),
                bd, snils, radioMale.Checked);
        }

        private void btnNewHistory_Click(object sender, EventArgs e)
        {
            ClearForm();
            currentHistory = null;
            currentFilePath = null;
            SetControlsEnabled(true);
            UpdateStatus("Создание новой истории. Введите данные пациента.");
        }

        private void btnOpenHistory_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentFilePath = openFileDialog.FileName;
                    currentHistory = PatientHistory.LoadFromFile(currentFilePath);
                    DisplayCurrentHistory();
                    SetControlsEnabled(true);
                    UpdateStatus($"История загружена из {currentFilePath}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке файла:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    currentFilePath = null;
                    currentHistory = null;
                    SetControlsEnabled(false);
                    UpdateStatus("Ошибка загрузки файла.");
                }
            }
        }

        private void btnSaveHistory_Click(object sender, EventArgs e)
        {
            if (currentHistory == null)
            {
                if (!ValidatePatientData()) return;
                currentHistory = CreateHistoryFromForm();
            }

            if (string.IsNullOrEmpty(currentFilePath))
            {
                string suggestedName = $"{txtSnils.Text.Trim()}_{txtLastName.Text.Trim()}.txt";
                saveFileDialog.FileName = suggestedName;
                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;
                currentFilePath = saveFileDialog.FileName;
            }

            try
            {
                // Вызываем обновленный метод SaveFile, который пишет TXT
                currentHistory.SaveFile(currentFilePath);

                UpdateStatus($"История сохранена в {currentFilePath}");
                MessageBox.Show("История успешно сохранена.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtLastName.Enabled = false;
                txtFirstName.Enabled = false;
                txtMiddleName.Enabled = false;
                mtxtBirthDate.Enabled = false;
                txtSnils.Enabled = false;
                radioMale.Enabled = false;
                radioFemale.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении:{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddObservation_Click(object sender, EventArgs e)
        {
            if (currentHistory == null)
            {
                if (!ValidatePatientData()) return;
                currentHistory = CreateHistoryFromForm();
            }

            if (!double.TryParse(txtWeight.Text.Trim(), out double w) ||
                !double.TryParse(txtHeight.Text.Trim(), out double h))
            {
                MessageBox.Show("Введите корректные числовые значения веса и роста.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime obsDate;
            if (!DateTime.TryParseExact(dtpObservationDate.Text, "dd.MM.yyyy HH:mm", null,
                System.Globalization.DateTimeStyles.None, out obsDate))
            {
                obsDate = DateTime.Now;
            }
            currentHistory.AddObservation(obsDate, w, h);

            var last = currentHistory.Observations[currentHistory.Observations.Count - 1];
            dgvObservations.Rows.Add(
                last.ObservationDate.ToString("dd.MM.yyyy HH:mm"),
                last.Weight, last.Height, last.Age,
                last.RecommendedWeight, last.RecommendedCalories);

            txtWeight.Clear();
            txtHeight.Clear();
        }

        private void btnDeleteHistory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || !File.Exists(currentFilePath))
            {
                MessageBox.Show("Файл истории не найден.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить файл истории?\n{currentFilePath}", "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    PatientHistory.DeleteFile(currentFilePath);
                    UpdateStatus($"Файл {currentFilePath} удален.");
                    ClearForm();
                    currentHistory = null;
                    currentFilePath = null;
                    SetControlsEnabled(false);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении файла:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCloseHistory_Click(object sender, EventArgs e)
        {
            ClearForm();
            currentHistory = null;
            currentFilePath = null;
            SetControlsEnabled(false);
            UpdateStatus("История закрыта. Создайте новую или откройте существующую");
        }
    }
}