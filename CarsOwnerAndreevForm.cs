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
    public partial class CarsOwnerAndreevForm : Form
    {
        public CarsOwnerAndreevForm()
        {
            InitializeComponent();
            this.Load += CarsOwnerAndreevForm_Load;
        }

        private void CarsOwnerAndreevForm_Load(object sender, EventArgs e)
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
                this.фильтр_автомобили_владельца_АндреевTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_автомобили_владельца_Андреев);
                фильтр_автомобили_владельца_АндреевDataGridView.DataSource = фильтр_автомобили_владельца_АндреевBindingSource;

                this.Text = "Автомобили - Андреев";
                lblTitle.Text = "Автомобили - Андреев";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 20: Скрываем поля связи
            foreach (DataGridViewColumn col in фильтр_автомобили_владельца_АндреевDataGridView.Columns)
            {
                if (col.HeaderText == "Код автомобиля" ||
                    col.HeaderText == "Код марки" ||
                    col.HeaderText == "Код водителя" ||
                    col.HeaderText == "Код сотрудника")
                {
                    col.Visible = false;
                }
            }

            фильтр_автомобили_владельца_АндреевDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_автомобили_владельца_АндреевDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            фильтр_автомобили_владельца_АндреевDataGridView.ReadOnly = true;
        }

        private void SetupNavigator()
        {
            if (фильтр_автомобили_владельца_АндреевBindingNavigator != null)
            {
                фильтр_автомобили_владельца_АндреевBindingNavigator.BindingSource = фильтр_автомобили_владельца_АндреевBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (фильтр_автомобили_владельца_АндреевBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите регистрационный номер для поиска:", "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < фильтр_автомобили_владельца_АндреевBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)фильтр_автомобили_владельца_АндреевBindingSource[i];
                    string regNumber = row["Регистрационный номер"].ToString();
                    if (regNumber.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    фильтр_автомобили_владельца_АндреевBindingSource.Position = foundIndex;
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
            if (фильтр_автомобили_владельца_АндреевBindingSource.Count == 0) return;

            string field = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите поле для фильтрации (Регистрационный номер, Марка, Цвет):",
                "Фильтр", "Регистрационный номер");
            string value = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите значение для фильтрации:", "Фильтр", "");

            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
            {
                try
                {
                    string filterField = field.Contains(" ") ? $"[{field}]" : field;
                    фильтр_автомобили_владельца_АндреевBindingSource.Filter = $"{filterField} LIKE '%{value}%'";

                    int count = фильтр_автомобили_владельца_АндреевBindingSource.Count;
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
            фильтр_автомобили_владельца_АндреевBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА ==========
        private void фильтр_автомобили_владельца_АндреевDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = фильтр_автомобили_владельца_АндреевDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (фильтр_автомобили_владельца_АндреевBindingSource.Sort == $"{sortColumn} ASC")
                фильтр_автомобили_владельца_АндреевBindingSource.Sort = $"{sortColumn} DESC";
            else
                фильтр_автомобили_владельца_АндреевBindingSource.Sort = $"{sortColumn} ASC";
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            CarsOwnerAndreevReportForm reportForm = new CarsOwnerAndreevReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void фильтр_автомобили_владельца_АндреевBindingNavigator_RefreshItems(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void фильтр_автомобили_владельца_АндреевDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}