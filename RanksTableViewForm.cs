using System;
using System.Data;
using System.Windows.Forms;

namespace GBDD
{
    public partial class RanksTableViewForm : Form
    {
        public RanksTableViewForm()
        {
            InitializeComponent();
            this.Load += RanksTableViewForm_Load;
        }

        private void RanksTableViewForm_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupGridView();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем данные
                this.званияTableAdapter.Fill(this.gIBDD_variant_22DataSet.Звания);
                званияDataGridView.DataSource = званияBindingSource;

                // Привязываем BindingNavigator для навигации
                званияBindingNavigator.BindingSource = званияBindingSource;

                // Пункт 15: Скрываем столбец "Код звания" (первичный ключ)
                foreach (DataGridViewColumn col in званияDataGridView.Columns)
                {
                    if (col.HeaderText == "Код звания")
                    {
                        col.Visible = false;
                        break;
                    }
                }

                // Заголовок
                this.Text = "Звания";
                lblTitle.Text = "Звания";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            званияDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            званияDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите наименование звания для поиска:", "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                for (int i = 0; i < званияBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)званияBindingSource[i];
                    string name = row["Наименование"].ToString();
                    if (name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        званияBindingSource.Position = i;
                        MessageBox.Show($"Звание найдено! (позиция {i + 1})", "Результат",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                MessageBox.Show("Звание не найдено.", "Результат",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ========== ФИЛЬТРАЦИЯ ==========
        private void btnFilter_Click(object sender, EventArgs e)
        {
            string field = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите поле для фильтрации (Наименование, Надбавка, Обязанности, Требования):",
                "Фильтр", "Наименование");

            string value = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите значение для фильтрации:", "Фильтр", "");

            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
            {
                try
                {
                    string filterField = field.Contains(" ") ? $"[{field}]" : field;
                    званияBindingSource.Filter = $"{filterField} LIKE '%{value}%'";

                    int count = званияBindingSource.Count;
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
            званияBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА ==========
        private void званияDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = званияDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (званияBindingSource.Sort == $"{sortColumn} ASC")
                званияBindingSource.Sort = $"{sortColumn} DESC";
            else
                званияBindingSource.Sort = $"{sortColumn} ASC";
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            RanksReportForm reportForm = new RanksReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void званияDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
    }
}