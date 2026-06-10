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
    public partial class MajorsForm : Form
    {
        public MajorsForm()
        {
            InitializeComponent();
            this.Load += MajorsForm_Load;
        }

        private void MajorsForm_Load(object sender, EventArgs e)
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
                this.фильтр_сотрудники_майорыTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_сотрудники_майоры);
                фильтр_сотрудники_майорыDataGridView.DataSource = фильтр_сотрудники_майорыBindingSource;

                this.Text = "Майоры";
                lblTitle.Text = "Майоры";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 20: Скрываем поля связи
            foreach (DataGridViewColumn col in фильтр_сотрудники_майорыDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            фильтр_сотрудники_майорыDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_сотрудники_майорыDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            фильтр_сотрудники_майорыDataGridView.ReadOnly = true;
        }

        private void SetupNavigator()
        {
            if (фильтр_сотрудники_майорыBindingNavigator != null)
            {
                фильтр_сотрудники_майорыBindingNavigator.BindingSource = фильтр_сотрудники_майорыBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (фильтр_сотрудники_майорыBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите ФИО для поиска:", "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < фильтр_сотрудники_майорыBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)фильтр_сотрудники_майорыBindingSource[i];
                    string fio = row["ФИО"].ToString();
                    if (fio.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    фильтр_сотрудники_майорыBindingSource.Position = foundIndex;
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
            if (фильтр_сотрудники_майорыBindingSource.Count == 0) return;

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
                        фильтр_сотрудники_майорыBindingSource.Filter = $"[{field}] = {numericValue}";
                    }
                    else
                    {
                        // Текстовые поля
                        string filterField = field.Contains(" ") ? $"[{field}]" : field;
                        фильтр_сотрудники_майорыBindingSource.Filter = $"{filterField} LIKE '%{value}%'";
                    }

                    int count = фильтр_сотрудники_майорыBindingSource.Count;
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
            фильтр_сотрудники_майорыBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА ==========
        private void фильтр_сотрудники_майорыDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = фильтр_сотрудники_майорыDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (фильтр_сотрудники_майорыBindingSource.Sort == $"{sortColumn} ASC")
                фильтр_сотрудники_майорыBindingSource.Sort = $"{sortColumn} DESC";
            else
                фильтр_сотрудники_майорыBindingSource.Sort = $"{sortColumn} ASC";
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            MajorsReportForm reportForm = new MajorsReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void фильтр_сотрудники_майорыBindingNavigator_RefreshItems(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void фильтр_сотрудники_майорыDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}