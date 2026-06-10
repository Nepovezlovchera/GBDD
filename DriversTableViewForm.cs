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
    public partial class DriversTableViewForm : Form
    {
        public DriversTableViewForm()
        {
            InitializeComponent();
            this.Load += DriversTableViewForm_Load;
        }

        private void водителиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.водителиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet1);
        }

        private void DriversTableViewForm_Load(object sender, EventArgs e)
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
                this.водителиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Водители);
                водителиDataGridView.DataSource = водителиBindingSource;

                // Заголовок
                this.Text = "Водители";
                lblTitle.Text = "Водители";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 20: Скрываем поля связи (первичный ключ и внешние ключи)
            foreach (DataGridViewColumn col in водителиDataGridView.Columns)
            {
                if (col.HeaderText == "Код водителя" ||      // первичный ключ
                    col.HeaderText == "Код сотрудника")      // внешний ключ (связь)
                {
                    col.Visible = false;
                }
            }

            водителиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            водителиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void SetupNavigator()
        {
            if (водителиBindingNavigator != null)
            {
                водителиBindingNavigator.BindingSource = водителиBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (водителиBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите ФИО для поиска:", "Поиск водителей", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < водителиBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)водителиBindingSource[i];
                    string fio = row["ФИО"].ToString();
                    if (fio.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    водителиBindingSource.Position = foundIndex;
                    MessageBox.Show($"Водитель найден! (позиция {foundIndex + 1})", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Водитель с ФИО, содержащим '{searchText}', не найден.", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ========== ФИЛЬТРАЦИЯ ==========
        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (водителиBindingSource.Count == 0) return;

            string field = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите поле для фильтрации (ФИО, Адрес, Категория удостоверения):",
                "Фильтр", "ФИО");
            string value = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите значение для фильтрации:", "Фильтр", "");

            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
            {
                // Используем квадратные скобки для полей с пробелами
                string filterField = field.Contains(" ") ? $"[{field}]" : field;
                водителиBindingSource.Filter = $"{filterField} LIKE '%{value}%'";
                int count = водителиBindingSource.Count;
                MessageBox.Show($"Найдено записей: {count}", "Результат фильтрации",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ========== СБРОС ФИЛЬТРА ==========
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            водителиBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА (клик по заголовку) ==========
        private void водителиDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = водителиDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (водителиBindingSource.Sort == $"{sortColumn} ASC")
                водителиBindingSource.Sort = $"{sortColumn} DESC";
            else
                водителиBindingSource.Sort = $"{sortColumn} ASC";
        }

        private void водителиBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void водителиDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            DriversReportForm reportForm = new DriversReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}