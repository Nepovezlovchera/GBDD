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
    public partial class SeniorLieutenant : Form
    {
        public SeniorLieutenant()
        {
            InitializeComponent();
            this.Load += SeniorLieutenant_Load;
        }

        private void SeniorLieutenant_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupGridView();
            SetupNavigator();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем данные
                this.фильтр_сотрудники_старшие_лейтенантыTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_сотрудники_старшие_лейтенанты);
                фильтр_сотрудники_старшие_лейтенантыDataGridView.DataSource = фильтр_сотрудники_старшие_лейтенантыBindingSource;

                this.Text = "Старшие лейтенанты";
                lblTitle.Text = "Старшие лейтенанты";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 20: Скрываем поля связи
            foreach (DataGridViewColumn col in фильтр_сотрудники_старшие_лейтенантыDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            фильтр_сотрудники_старшие_лейтенантыDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_сотрудники_старшие_лейтенантыDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            фильтр_сотрудники_старшие_лейтенантыDataGridView.ReadOnly = true;
        }

        private void SetupNavigator()
        {
            if (фильтр_сотрудники_старшие_лейтенантыBindingNavigator != null)
            {
                фильтр_сотрудники_старшие_лейтенантыBindingNavigator.BindingSource = фильтр_сотрудники_старшие_лейтенантыBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (фильтр_сотрудники_старшие_лейтенантыBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите ФИО для поиска:", "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < фильтр_сотрудники_старшие_лейтенантыBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)фильтр_сотрудники_старшие_лейтенантыBindingSource[i];
                    string fio = row["ФИО"].ToString();
                    if (fio.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    фильтр_сотрудники_старшие_лейтенантыBindingSource.Position = foundIndex;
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

        // ========== ФИЛЬТРАЦИЯ (с поддержкой числовых полей) ==========
        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (фильтр_сотрудники_старшие_лейтенантыBindingSource.Count == 0) return;

            string field = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите поле для фильтрации (ФИО, Пол, Адрес, Возраст, Оклад):",
                "Фильтр", "ФИО");
            string value = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите значение для фильтрации:", "Фильтр", "");

            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
            {
                try
                {
                    // Числовые поля
                    if (field == "Возраст" || field == "Оклад")
                    {
                        int numericValue = Convert.ToInt32(value);
                        фильтр_сотрудники_старшие_лейтенантыBindingSource.Filter = $"[{field}] = {numericValue}";
                    }
                    else
                    {
                        // Текстовые поля
                        string filterField = field.Contains(" ") ? $"[{field}]" : field;
                        фильтр_сотрудники_старшие_лейтенантыBindingSource.Filter = $"{filterField} LIKE '%{value}%'";
                    }

                    int count = фильтр_сотрудники_старшие_лейтенантыBindingSource.Count;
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
            фильтр_сотрудники_старшие_лейтенантыBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА ==========
        private void фильтр_сотрудники_старшие_лейтенантыDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = фильтр_сотрудники_старшие_лейтенантыDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (фильтр_сотрудники_старшие_лейтенантыBindingSource.Sort == $"{sortColumn} ASC")
                фильтр_сотрудники_старшие_лейтенантыBindingSource.Sort = $"{sortColumn} DESC";
            else
                фильтр_сотрудники_старшие_лейтенантыBindingSource.Sort = $"{sortColumn} ASC";
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            SeniorLieutenantReportForm reportForm = new SeniorLieutenantReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void фильтр_сотрудники_старшие_лейтенантыBindingNavigator_RefreshItems(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void фильтр_сотрудники_старшие_лейтенантыDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}