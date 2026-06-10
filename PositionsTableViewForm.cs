using System;
using System.Data;
using System.Windows.Forms;

namespace GBDD
{
    public partial class PositionsTableViewForm : Form
    {
        public PositionsTableViewForm()
        {
            InitializeComponent();
            this.Load += PositionsTableViewForm_Load;
        }

        private void PositionsTableViewForm_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupGridView();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем данные
                this.должностиTableAdapter.Fill(this.gIBDD_variant_22DataSet.Должности);
                должностиDataGridView.DataSource = должностиBindingSource;

                // Привязываем BindingNavigator для навигации по записям (пункт 21)
                if (bindingNavigator1 != null)
                    bindingNavigator1.BindingSource = должностиBindingSource;

                // Заголовок
                this.Text = "Должности";
                lblTitle.Text = "Должности";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Скрываем первичный ключ по заголовку "Код должности"
            foreach (DataGridViewColumn col in должностиDataGridView.Columns)
            {
                if (col.HeaderText == "Код должности")
                {
                    col.Visible = false;
                    break;
                }
            }

            должностиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            должностиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите наименование должности для поиска:", "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < должностиBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)должностиBindingSource[i];
                    string name = row["Наименование должности"].ToString();
                    if (name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    должностиBindingSource.Position = foundIndex;
                    MessageBox.Show($"Должность найдена! (позиция {foundIndex + 1})", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Должность с наименованием, содержащим '{searchText}', не найдена.", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ========== ФИЛЬТРАЦИЯ ==========
        private void btnFilter_Click(object sender, EventArgs e)
        {
            string field = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите поле для фильтрации (Наименование должности, Оклад, Обязанности, Требования):",
                "Фильтр",
                "Наименование должности");

            string value = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите значение для фильтрации:", "Фильтр", "");

            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
            {
                try
                {
                    string filterField = field.Contains(" ") ? $"[{field}]" : field;
                    должностиBindingSource.Filter = $"{filterField} LIKE '%{value}%'";

                    int count = должностиBindingSource.Count;
                    MessageBox.Show($"Найдено записей: {count}", "Результат фильтрации",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            должностиBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА ==========
        private void должностиDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = должностиDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (должностиBindingSource.Sort == $"{sortColumn} ASC")
                должностиBindingSource.Sort = $"{sortColumn} DESC";
            else
                должностиBindingSource.Sort = $"{sortColumn} ASC";
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            PositionsReportForm reportForm = new PositionsReportForm();
            reportForm.ShowDialog();
        }

        // Обязательные методы для дизайнера
        private void должностиDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void bindingNavigator1_RefreshItems(object sender, EventArgs e) { }
    }
}