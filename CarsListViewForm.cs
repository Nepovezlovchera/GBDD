using System;
using System.Data;
using System.Windows.Forms;

namespace GBDD
{
    public partial class CarsListViewForm : Form
    {
        public CarsListViewForm()
        {
            InitializeComponent();
            this.Load += CarsListViewForm_Load;
        }

        private void CarsListViewForm_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupGridView();
            SetupNavigator();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем данные из представления "Список автомобилей"
                this.список_автомобилейTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Список_автомобилей);
                список_автомобилейDataGridView.DataSource = список_автомобилейBindingSource;

                int rowCount = список_автомобилейBindingSource.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 20: Скрываем поля связи (если есть в представлении)
            foreach (DataGridViewColumn col in список_автомобилейDataGridView.Columns)
            {
                if (col.HeaderText == "Код автомобиля" ||
                    col.HeaderText == "Код марки" ||
                    col.HeaderText == "Код водителя" ||
                    col.HeaderText == "Код сотрудника")
                {
                    col.Visible = false;
                }
            }

            список_автомобилейDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            список_автомобилейDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            список_автомобилейDataGridView.ReadOnly = true;
        }

        private void SetupNavigator()
        {
            if (список_автомобилейBindingNavigator != null)
            {
                список_автомобилейBindingNavigator.BindingSource = список_автомобилейBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (список_автомобилейBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите регистрационный номер или марку для поиска:", "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < список_автомобилейBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)список_автомобилейBindingSource[i];
                    string regNumber = row["Регистрационный номер"].ToString();
                    string mark = row["Марка"].ToString();
                    if (regNumber.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        mark.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    список_автомобилейBindingSource.Position = foundIndex;
                    MessageBox.Show($"Запись найдена! (позиция {foundIndex + 1})", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Запись с номером или маркой, содержащим '{searchText}', не найдена.", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ========== ФИЛЬТРАЦИЯ ==========
        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (список_автомобилейBindingSource.Count == 0) return;

            string field = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите поле для фильтрации (Регистрационный номер, Марка, Владелец):",
                "Фильтр", "Регистрационный номер");
            string value = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите значение для фильтрации:", "Фильтр", "");

            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
            {
                string filterField = field.Contains(" ") ? $"[{field}]" : field;
                список_автомобилейBindingSource.Filter = $"{filterField} LIKE '%{value}%'";
                int count = список_автомобилейBindingSource.Count;
                MessageBox.Show($"Найдено записей: {count}", "Результат фильтрации",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ========== СБРОС ФИЛЬТРА ==========
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            список_автомобилейBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА ==========
        private void список_автомобилейDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = список_автомобилейDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (список_автомобилейBindingSource.Sort == $"{sortColumn} ASC")
                список_автомобилейBindingSource.Sort = $"{sortColumn} DESC";
            else
                список_автомобилейBindingSource.Sort = $"{sortColumn} ASC";
        }

        private void список_автомобилейBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void список_автомобилейDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            CarsListReportForm reportForm = new CarsListReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}