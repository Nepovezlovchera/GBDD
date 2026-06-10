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
    public partial class CarsOwnerShevtsovForm : Form
    {
        public CarsOwnerShevtsovForm()
        {
            InitializeComponent();
            this.Load += CarsOwnerShevtsovForm_Load;
        }

        private void CarsOwnerShevtsovForm_Load(object sender, EventArgs e)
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
                this.фильтр_автомобили_владельца_ШевцовTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_автомобили_владельца_Шевцов);
                фильтр_автомобили_владельца_ШевцовDataGridView.DataSource = фильтр_автомобили_владельца_ШевцовBindingSource;

                this.Text = "Автомобили - Шевцов";
                lblTitle.Text = "Автомобили - Шевцов";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 20: Скрываем поля связи
            foreach (DataGridViewColumn col in фильтр_автомобили_владельца_ШевцовDataGridView.Columns)
            {
                if (col.HeaderText == "Код автомобиля" ||
                    col.HeaderText == "Код марки" ||
                    col.HeaderText == "Код водителя" ||
                    col.HeaderText == "Код сотрудника")
                {
                    col.Visible = false;
                }
            }

            фильтр_автомобили_владельца_ШевцовDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_автомобили_владельца_ШевцовDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            фильтр_автомобили_владельца_ШевцовDataGridView.ReadOnly = true;
        }

        private void SetupNavigator()
        {
            if (фильтр_автомобили_владельца_ШевцовBindingNavigator != null)
            {
                фильтр_автомобили_владельца_ШевцовBindingNavigator.BindingSource = фильтр_автомобили_владельца_ШевцовBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (фильтр_автомобили_владельца_ШевцовBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите регистрационный номер для поиска:", "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < фильтр_автомобили_владельца_ШевцовBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)фильтр_автомобили_владельца_ШевцовBindingSource[i];
                    string regNumber = row["Регистрационный номер"].ToString();
                    if (regNumber.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    фильтр_автомобили_владельца_ШевцовBindingSource.Position = foundIndex;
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
            if (фильтр_автомобили_владельца_ШевцовBindingSource.Count == 0) return;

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
                    фильтр_автомобили_владельца_ШевцовBindingSource.Filter = $"{filterField} LIKE '%{value}%'";

                    int count = фильтр_автомобили_владельца_ШевцовBindingSource.Count;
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
            фильтр_автомобили_владельца_ШевцовBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА ==========
        private void фильтр_автомобили_владельца_ШевцовDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = фильтр_автомобили_владельца_ШевцовDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (фильтр_автомобили_владельца_ШевцовBindingSource.Sort == $"{sortColumn} ASC")
                фильтр_автомобили_владельца_ШевцовBindingSource.Sort = $"{sortColumn} DESC";
            else
                фильтр_автомобили_владельца_ШевцовBindingSource.Sort = $"{sortColumn} ASC";
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            CarsOwnerShevtsovReportForm reportForm = new CarsOwnerShevtsovReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void фильтр_автомобили_владельца_ШевцовBindingNavigator_RefreshItems(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void фильтр_автомобили_владельца_ШевцовDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}