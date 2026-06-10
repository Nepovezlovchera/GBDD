using System;
using System.Data;
using System.Windows.Forms;

namespace GBDD
{
    public partial class StolenListViewForm : Form
    {
        public StolenListViewForm()
        {
            InitializeComponent();
            this.Load += StolenListViewForm_Load;
        }

        private void StolenListViewForm_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupGridView();
            SetupNavigator();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем данные из представления "Список угонов"
                this.список_угоновTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Список_угонов);
                список_угоновDataGridView.DataSource = список_угоновBindingSource;

                int rowCount = список_угоновBindingSource.Count;
                this.Text = "Список угонов";
                lblTitle.Text = "Список угонов";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 20: Скрываем поля связи
            foreach (DataGridViewColumn col in список_угоновDataGridView.Columns)
            {
                if (col.HeaderText == "Код угона" ||
                    col.HeaderText == "Код автомобиля" ||
                    col.HeaderText == "Код водителя" ||
                    col.HeaderText == "Код сотрудника")
                {
                    col.Visible = false;
                }
            }

            список_угоновDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            список_угоновDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            список_угоновDataGridView.ReadOnly = true;
        }

        private void SetupNavigator()
        {
            if (список_угоновBindingNavigator != null)
            {
                список_угоновBindingNavigator.BindingSource = список_угоновBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (список_угоновBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите регистрационный номер или дату угона для поиска:",
                "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < список_угоновBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)список_угоновBindingSource[i];
                    string regNumber = row["Регистрационный номер"].ToString();
                    string date = row["Дата угона"].ToString();

                    if (regNumber.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        date.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    список_угоновBindingSource.Position = foundIndex;
                    MessageBox.Show($"Запись найдена! (позиция {foundIndex + 1})", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Запись с номером или датой, содержащей '{searchText}', не найдена.",
                                    "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ========== ФИЛЬТРАЦИЯ ==========
        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (список_угоновBindingSource.Count == 0) return;

            string field = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите поле для фильтрации (Регистрационный номер, Марка, Дата угона, Обстоятельства):",
                "Фильтр", "Регистрационный номер");
            string value = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите значение для фильтрации:", "Фильтр", "");

            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
            {
                try
                {
                    // Проверяем, является ли поле датой
                    if (field == "Дата угона" || field == "Дата обращения" || field == "Дата нахождения")
                    {
                        DateTime dateValue = DateTime.Parse(value);
                        список_угоновBindingSource.Filter = $"[{field}] = #{dateValue:MM/dd/yyyy}#";
                    }
                    else
                    {
                        string filterField = field.Contains(" ") ? $"[{field}]" : field;
                        список_угоновBindingSource.Filter = $"{filterField} LIKE '%{value}%'";
                    }

                    int count = список_угоновBindingSource.Count;
                    MessageBox.Show($"Найдено записей: {count}", "Результат фильтрации",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Ошибка: Для поля даты введите дату в формате ДД.ММ.ГГГГ",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            список_угоновBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА ==========
        private void список_угоновDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = список_угоновDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (список_угоновBindingSource.Sort == $"{sortColumn} ASC")
                список_угоновBindingSource.Sort = $"{sortColumn} DESC";
            else
                список_угоновBindingSource.Sort = $"{sortColumn} ASC";
        }

        private void список_угоновBindingNavigator_RefreshItems(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void список_угоновDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            StolenListReportForm reportForm = new StolenListReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}