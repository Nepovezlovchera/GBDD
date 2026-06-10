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
    public partial class BrandsTableViewForm : Form
    {
        public BrandsTableViewForm()
        {
            InitializeComponent();
            this.Load += BrandsTableViewForm_Load;
        }

        private void марки_автомобилейBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.марки_автомобилейBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet1);
        }

        private void BrandsTableViewForm_Load(object sender, EventArgs e)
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
                this.марки_автомобилейTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Марки_автомобилей);
                марки_автомобилейDataGridView.DataSource = марки_автомобилейBindingSource;

                // Заголовок
                this.Text = "Марки автомобилей";
                lblTitle.Text = "Марки автомобилей";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 20: Скрываем поля связи (первичный ключ)
            foreach (DataGridViewColumn col in марки_автомобилейDataGridView.Columns)
            {
                if (col.HeaderText == "Код марки")
                {
                    col.Visible = false;
                    break;
                }
            }

            марки_автомобилейDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            марки_автомобилейDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void SetupNavigator()
        {
            if (марки_автомобилейBindingNavigator != null)
            {
                марки_автомобилейBindingNavigator.BindingSource = марки_автомобилейBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (марки_автомобилейBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите наименование марки для поиска:", "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < марки_автомобилейBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)марки_автомобилейBindingSource[i];
                    string name = row["Наименование"].ToString();
                    if (name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    марки_автомобилейBindingSource.Position = foundIndex;
                    MessageBox.Show($"Марка найдена! (позиция {foundIndex + 1})", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Марка с наименованием, содержащим '{searchText}', не найдена.", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ========== ФИЛЬТРАЦИЯ ==========
        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (марки_автомобилейBindingSource.Count == 0) return;

            string field = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите поле для фильтрации (Наименование, Описание):",
                "Фильтр", "Наименование");
            string value = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите значение для фильтрации:", "Фильтр", "");

            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
            {
                // Используем квадратные скобки для полей с пробелами
                string filterField = field.Contains(" ") ? $"[{field}]" : field;
                марки_автомобилейBindingSource.Filter = $"{filterField} LIKE '%{value}%'";
                int count = марки_автомобилейBindingSource.Count;
                MessageBox.Show($"Найдено записей: {count}", "Результат фильтрации",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ========== СБРОС ФИЛЬТРА ==========
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            марки_автомобилейBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА (клик по заголовку) ==========
        private void марки_автомобилейDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = марки_автомобилейDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (марки_автомобилейBindingSource.Sort == $"{sortColumn} ASC")
                марки_автомобилейBindingSource.Sort = $"{sortColumn} DESC";
            else
                марки_автомобилейBindingSource.Sort = $"{sortColumn} ASC";
        }

        private void марки_автомобилейBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void марки_автомобилейDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            BrandsReportForm reportForm = new BrandsReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}