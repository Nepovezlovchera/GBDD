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
    public partial class StolenCarsTableViewForm : Form
    {
        public StolenCarsTableViewForm()
        {
            InitializeComponent();
            this.Load += StolenCarsTableViewForm_Load;
        }

        private void автомобили_в_угонеBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.автомобили_в_угонеBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet1);
        }

        private void StolenCarsTableViewForm_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupGridView();
            SetupNavigator();
        }

        private void LoadData()
        {
            try
            {
                this.автомобили_в_угонеTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Автомобили_в_угоне);
                автомобили_в_угонеDataGridView.DataSource = автомобили_в_угонеBindingSource;
                this.Text = "Автомобили в угоне";
                lblTitle.Text = "Автомобили в угоне";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            foreach (DataGridViewColumn col in автомобили_в_угонеDataGridView.Columns)
            {
                if (col.HeaderText == "Код угона" ||
                    col.HeaderText == "Код автомобиля" ||
                    col.HeaderText == "Код водителя" ||
                    col.HeaderText == "Код сотрудника")
                {
                    col.Visible = false;
                }
            }

            автомобили_в_угонеDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            автомобили_в_угонеDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void SetupNavigator()
        {
            if (автомобили_в_угонеBindingNavigator != null)
            {
                автомобили_в_угонеBindingNavigator.BindingSource = автомобили_в_угонеBindingSource;
            }
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (автомобили_в_угонеBindingSource.Count == 0) return;

            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите дату угона (ДД.ММ.ГГГГ) или часть обстоятельств для поиска:",
                "Поиск", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < автомобили_в_угонеBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)автомобили_в_угонеBindingSource[i];
                    string date = row["Дата угона"].ToString();
                    string circumstances = row["Обстоятельства угона"].ToString();

                    if (date.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        circumstances.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    автомобили_в_угонеBindingSource.Position = foundIndex;
                    MessageBox.Show($"Запись найдена! (позиция {foundIndex + 1})", "Результат",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Запись с датой или обстоятельствами, содержащими '{searchText}', не найдена.",
                                    "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ========== ФИЛЬТРАЦИЯ (с поддержкой дат) ==========
        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (автомобили_в_угонеBindingSource.Count == 0) return;

            string field = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите поле для фильтрации (Дата угона, Дата обращения, Обстоятельства угона, Отметка об нахождении):",
                "Фильтр", "Дата угона");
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
                        автомобили_в_угонеBindingSource.Filter = $"[{field}] = #{dateValue:MM/dd/yyyy}#";
                    }
                    else
                    {
                        string filterField = field.Contains(" ") ? $"[{field}]" : field;
                        автомобили_в_угонеBindingSource.Filter = $"{filterField} LIKE '%{value}%'";
                    }

                    int count = автомобили_в_угонеBindingSource.Count;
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
            автомобили_в_угонеBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== СОРТИРОВКА ==========
        private void автомобили_в_угонеDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = автомобили_в_угонеDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            string sortColumn = columnName.Contains(" ") ? $"[{columnName}]" : columnName;

            if (автомобили_в_угонеBindingSource.Sort == $"{sortColumn} ASC")
                автомобили_в_угонеBindingSource.Sort = $"{sortColumn} DESC";
            else
                автомобили_в_угонеBindingSource.Sort = $"{sortColumn} ASC";
        }

        private void автомобили_в_угонеBindingNavigator_RefreshItems(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void автомобили_в_угонеDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            StolenCarsReportForm reportForm = new StolenCarsReportForm();
            reportForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}