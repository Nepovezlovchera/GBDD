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
    public partial class RegistrarsForm : Form
    {
        public RegistrarsForm()
        {
            InitializeComponent();
            this.Load += RegistrarsForm_Load;
        }

        private void RegistrarsForm_Load(object sender, EventArgs e)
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
                this.фильтр_сотрудники_регистраторыTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_сотрудники_регистраторы);
                фильтр_сотрудники_регистраторыDataGridView.DataSource = фильтр_сотрудники_регистраторыBindingSource;

                this.Text = "Регистраторы";
                lblTitle.Text = "Регистраторы";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 20: Скрываем поля связи
            foreach (DataGridViewColumn col in фильтр_сотрудники_регистраторыDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            фильтр_сотрудники_регистраторыDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_сотрудники_регистраторыDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            фильтр_сотрудники_регистраторыDataGridView.ReadOnly = true;
        }

        private void SetupNavigator()
        {
            if (фильтр_сотрудники_регистраторыBindingNavigator != null)
            {
                фильтр_сотрудники_регистраторыBindingNavigator.BindingSource = фильтр_сотрудники_регистраторыBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (фильтр_сотрудники_регистраторыBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите ФИО для поиска:", "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < фильтр_сотрудники_регистраторыBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)фильтр_сотрудники_регистраторыBindingSource[i];
                    string fio = row["ФИО"].ToString();
                    if (fio.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    фильтр_сотрудники_регистраторыBindingSource.Position = foundIndex;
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
            if (фильтр_сотрудники_регистраторыBindingSource.Count == 0) return;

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
                        фильтр_сотрудники_регистраторыBindingSource.Filter = $"[{field}] = {numericValue}";
                    }
                    else
                    {
                        string filterField = field.Contains(" ") ? $"[{field}]" : field;
                        фильтр_сотрудники_регистраторыBindingSource.Filter = $"{filterField} LIKE '%{value}%'";
                    }

                    int count = фильтр_сотрудники_регистраторыBindingSource.Count;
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
            фильтр_сотрудники_регистраторыBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА ==========
        private void фильтр_сотрудники_регистраторыDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = фильтр_сотрудники_регистраторыDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (фильтр_сотрудники_регистраторыBindingSource.Sort == $"{sortColumn} ASC")
                фильтр_сотрудники_регистраторыBindingSource.Sort = $"{sortColumn} DESC";
            else
                фильтр_сотрудники_регистраторыBindingSource.Sort = $"{sortColumn} ASC";
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            RegistrarsReportForm reportForm = new RegistrarsReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Дополнительная кнопка (если нужна)
        }

        private void фильтр_сотрудники_регистраторыBindingNavigator_RefreshItems(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void фильтр_сотрудники_регистраторыDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}