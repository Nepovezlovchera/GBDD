using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GBDD
{
    public partial class LieutenantColonelsForm : Form
    {
        public LieutenantColonelsForm()
        {
            InitializeComponent();
            this.Load += LieutenantColonelsForm_Load;
        }

        private void LieutenantColonelsForm_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupGridView();
            SetupNavigator();
        }

        private void LoadData()
        {
            try
            {
                // Используем правильные имена из конструктора (фильр_...)
                this.фильр_сотрудники_подполковникиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильр_сотрудники_подполковники);
                фильр_сотрудники_подполковникиDataGridView.DataSource = фильр_сотрудники_подполковникиBindingSource;

                this.Text = "Подполковники";
                lblTitle.Text = "Подполковники";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 20: Скрываем поля связи
            foreach (DataGridViewColumn col in фильр_сотрудники_подполковникиDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            фильр_сотрудники_подполковникиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильр_сотрудники_подполковникиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            фильр_сотрудники_подполковникиDataGridView.ReadOnly = true;
        }

        private void SetupNavigator()
        {
            if (фильр_сотрудники_подполковникиBindingNavigator != null)
            {
                фильр_сотрудники_подполковникиBindingNavigator.BindingSource = фильр_сотрудники_подполковникиBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (фильр_сотрудники_подполковникиBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите ФИО для поиска:", "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < фильр_сотрудники_подполковникиBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)фильр_сотрудники_подполковникиBindingSource[i];
                    string fio = row["ФИО"].ToString();
                    if (fio.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    фильр_сотрудники_подполковникиBindingSource.Position = foundIndex;
                    MessageBox.Show($"Сотрудник найден! (позиция {foundIndex + 1})", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Сотрудник с ФИО, содержащим '{searchText}', не найден.", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ========== ФИЛЬТРАЦИЯ ==========
        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (фильр_сотрудники_подполковникиBindingSource.Count == 0) return;

            string field = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите поле для фильтрации (ФИО, Пол, Адрес, Возраст, Оклад):",
                "Фильтр", "ФИО");
            string value = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите значение для фильтрации:", "Фильтр", "");

            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
            {
                try
                {
                    if (field == "Возраст" || field == "Оклад")
                    {
                        int numericValue = Convert.ToInt32(value);
                        фильр_сотрудники_подполковникиBindingSource.Filter = $"[{field}] = {numericValue}";
                    }
                    else
                    {
                        string filterField = field.Contains(" ") ? $"[{field}]" : field;
                        фильр_сотрудники_подполковникиBindingSource.Filter = $"{filterField} LIKE '%{value}%'";
                    }

                    int count = фильр_сотрудники_подполковникиBindingSource.Count;
                    MessageBox.Show($"Найдено записей: {count}", "Результат фильтрации",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (FormatException)
                {
                    MessageBox.Show($"Ошибка: Для поля '{field}' введите число.", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ========== СБРОС ФИЛЬТРА ==========
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            фильр_сотрудники_подполковникиBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА ==========
        private void фильр_сотрудники_подполковникиDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = фильр_сотрудники_подполковникиDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (фильр_сотрудники_подполковникиBindingSource.Sort == $"{sortColumn} ASC")
                фильр_сотрудники_подполковникиBindingSource.Sort = $"{sortColumn} DESC";
            else
                фильр_сотрудники_подполковникиBindingSource.Sort = $"{sortColumn} ASC";
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            // Создайте форму отчёта с аналогичными именами
            LieutenantColonelsReportForm reportForm = new LieutenantColonelsReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void фильр_сотрудники_подполковникиBindingNavigator_RefreshItems(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void фильр_сотрудники_подполковникиDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}