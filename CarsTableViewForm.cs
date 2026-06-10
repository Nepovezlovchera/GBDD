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
    public partial class CarsTableViewForm : Form
    {
        public CarsTableViewForm()
        {
            InitializeComponent();
            this.Load += CarsTableViewForm_Load;
        }

        private void автомобилиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.автомобилиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet1);
        }

        private void CarsTableViewForm_Load(object sender, EventArgs e)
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
                this.автомобилиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Автомобили);
                автомобилиDataGridView.DataSource = автомобилиBindingSource;

                // Заголовок
                this.Text = "Автомобили";
                lblTitle.Text = "Автомобили";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 20: Скрываем поля связи
            foreach (DataGridViewColumn col in автомобилиDataGridView.Columns)
            {
                if (col.HeaderText == "Код автомобиля" ||   // первичный ключ
                    col.HeaderText == "Код марки" ||        // внешний ключ
                    col.HeaderText == "Код водителя" ||     // внешний ключ
                    col.HeaderText == "Код сотрудника")     // внешний ключ
                {
                    col.Visible = false;
                }
            }

            автомобилиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            автомобилиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void SetupNavigator()
        {
            if (автомобилиBindingNavigator != null)
            {
                автомобилиBindingNavigator.BindingSource = автомобилиBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (автомобилиBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите регистрационный номер для поиска:", "Поиск автомобилей", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < автомобилиBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)автомобилиBindingSource[i];
                    string regNumber = row["Регистрационный номер"].ToString();
                    if (regNumber.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    автомобилиBindingSource.Position = foundIndex;
                    MessageBox.Show($"Автомобиль найден! (позиция {foundIndex + 1})", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Автомобиль с номером, содержащим '{searchText}', не найден.", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ========== ФИЛЬТРАЦИЯ ==========
        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (автомобилиBindingSource.Count == 0) return;

            string field = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите поле для фильтрации (Регистрационный номер, Номер кузова, Номер двигателя, Цвет):",
                "Фильтр", "Регистрационный номер");
            string value = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите значение для фильтрации:", "Фильтр", "");

            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
            {
                // Используем квадратные скобки для полей с пробелами
                string filterField = field.Contains(" ") ? $"[{field}]" : field;
                автомобилиBindingSource.Filter = $"{filterField} LIKE '%{value}%'";
                int count = автомобилиBindingSource.Count;
                MessageBox.Show($"Найдено записей: {count}", "Результат фильтрации",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ========== СБРОС ФИЛЬТРА ==========
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            автомобилиBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА (клик по заголовку) ==========
        private void автомобилиDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = автомобилиDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (автомобилиBindingSource.Sort == $"{sortColumn} ASC")
                автомобилиBindingSource.Sort = $"{sortColumn} DESC";
            else
                автомобилиBindingSource.Sort = $"{sortColumn} ASC";
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void автомобилиBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void автомобилиDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            CarsReportForm reportForm = new CarsReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}