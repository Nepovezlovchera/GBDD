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
    public partial class StolenNotFoundForm : Form
    {
        public StolenNotFoundForm()
        {
            InitializeComponent();
            this.Load += StolenNotFoundForm_Load;
        }

        private void StolenNotFoundForm_Load(object sender, EventArgs e)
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
                this.фильтр_угоны_не_найденныеTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_угоны_не_найденные);
                фильтр_угоны_не_найденныеDataGridView.DataSource = фильтр_угоны_не_найденныеBindingSource;

                this.Text = "Угоны - Не найденные";
                lblTitle.Text = "Угоны - Не найденные";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 20: Скрываем поля связи
            foreach (DataGridViewColumn col in фильтр_угоны_не_найденныеDataGridView.Columns)
            {
                if (col.HeaderText == "Код угона" ||
                    col.HeaderText == "Код автомобиля" ||
                    col.HeaderText == "Код водителя" ||
                    col.HeaderText == "Код сотрудника")
                {
                    col.Visible = false;
                }
            }

            фильтр_угоны_не_найденныеDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_угоны_не_найденныеDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            фильтр_угоны_не_найденныеDataGridView.ReadOnly = true;
        }

        private void SetupNavigator()
        {
            if (фильтр_угоны_не_найденныеBindingNavigator != null)
            {
                фильтр_угоны_не_найденныеBindingNavigator.BindingSource = фильтр_угоны_не_найденныеBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (фильтр_угоны_не_найденныеBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите дату угона или регистрационный номер для поиска:", "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < фильтр_угоны_не_найденныеBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)фильтр_угоны_не_найденныеBindingSource[i];
                    string date = row["Дата угона"].ToString();
                    string regNumber = row["Регистрационный номер"].ToString();
                    if (date.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        regNumber.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    фильтр_угоны_не_найденныеBindingSource.Position = foundIndex;
                    MessageBox.Show($"Запись найдена! (позиция {foundIndex + 1})", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Запись с датой или номером, содержащим '{searchText}', не найдена.", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ========== ФИЛЬТРАЦИЯ ==========
        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (фильтр_угоны_не_найденныеBindingSource.Count == 0) return;

            string field = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите поле для фильтрации (Дата угона, Дата обращения, Регистрационный номер):",
                "Фильтр", "Дата угона");
            string value = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите значение для фильтрации:", "Фильтр", "");

            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
            {
                try
                {
                    // Для полей с датой
                    if (field == "Дата угона" || field == "Дата обращения" || field == "Дата нахождения")
                    {
                        DateTime dateValue = DateTime.Parse(value);
                        фильтр_угоны_не_найденныеBindingSource.Filter = $"[{field}] = #{dateValue:MM/dd/yyyy}#";
                    }
                    else
                    {
                        string filterField = field.Contains(" ") ? $"[{field}]" : field;
                        фильтр_угоны_не_найденныеBindingSource.Filter = $"{filterField} LIKE '%{value}%'";
                    }

                    int count = фильтр_угоны_не_найденныеBindingSource.Count;
                    MessageBox.Show($"Найдено записей: {count}", "Результат фильтрации",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (FormatException)
                {
                    MessageBox.Show($"Ошибка: Для поля '{field}' введите дату в формате ДД.ММ.ГГГГ.", "Ошибка",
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
            фильтр_угоны_не_найденныеBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА ==========
        private void фильтр_угоны_не_найденныеDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = фильтр_угоны_не_найденныеDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (фильтр_угоны_не_найденныеBindingSource.Sort == $"{sortColumn} ASC")
                фильтр_угоны_не_найденныеBindingSource.Sort = $"{sortColumn} DESC";
            else
                фильтр_угоны_не_найденныеBindingSource.Sort = $"{sortColumn} ASC";
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            StolenNotFoundReportForm reportForm = new StolenNotFoundReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void фильтр_угоны_не_найденныеBindingNavigator_RefreshItems(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void фильтр_угоны_не_найденныеDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}