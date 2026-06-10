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
    public partial class InvestigatorForm : Form
    {
        public InvestigatorForm()
        {
            InitializeComponent();
            this.Load += InvestigatorForm_Load;
        }

        private void InvestigatorForm_Load(object sender, EventArgs e)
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
                this.фильтр_сотрудники_дознавательTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_сотрудники_дознаватель);
                фильтр_сотрудники_дознавательDataGridView.DataSource = фильтр_сотрудники_дознавательBindingSource;

                this.Text = "Дознаватель";
                lblTitle.Text = "Дознаватель";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 20: Скрываем поля связи
            foreach (DataGridViewColumn col in фильтр_сотрудники_дознавательDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            фильтр_сотрудники_дознавательDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_сотрудники_дознавательDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            фильтр_сотрудники_дознавательDataGridView.ReadOnly = true;
        }

        private void SetupNavigator()
        {
            if (фильтр_сотрудники_дознавательBindingNavigator != null)
            {
                фильтр_сотрудники_дознавательBindingNavigator.BindingSource = фильтр_сотрудники_дознавательBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (фильтр_сотрудники_дознавательBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите ФИО для поиска:", "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < фильтр_сотрудники_дознавательBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)фильтр_сотрудники_дознавательBindingSource[i];
                    string fio = row["ФИО"].ToString();
                    if (fio.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    фильтр_сотрудники_дознавательBindingSource.Position = foundIndex;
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
            if (фильтр_сотрудники_дознавательBindingSource.Count == 0) return;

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
                        фильтр_сотрудники_дознавательBindingSource.Filter = $"[{field}] = {numericValue}";
                    }
                    else
                    {
                        string filterField = field.Contains(" ") ? $"[{field}]" : field;
                        фильтр_сотрудники_дознавательBindingSource.Filter = $"{filterField} LIKE '%{value}%'";
                    }

                    int count = фильтр_сотрудники_дознавательBindingSource.Count;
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
            фильтр_сотрудники_дознавательBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА ==========
        private void фильтр_сотрудники_дознавательDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = фильтр_сотрудники_дознавательDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (фильтр_сотрудники_дознавательBindingSource.Sort == $"{sortColumn} ASC")
                фильтр_сотрудники_дознавательBindingSource.Sort = $"{sortColumn} DESC";
            else
                фильтр_сотрудники_дознавательBindingSource.Sort = $"{sortColumn} ASC";
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            InvestigatorReportForm reportForm = new InvestigatorReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void фильтр_сотрудники_дознавательBindingNavigator_RefreshItems(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void фильтр_сотрудники_дознавательDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}