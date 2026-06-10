using System;
using System.Data;
using System.Windows.Forms;

namespace GBDD
{
    public partial class HRTableViewForm : Form
    {
        public HRTableViewForm()
        {
            InitializeComponent();
            this.Load += HRTableViewForm_Load;
        }

        private void HRTableViewForm_Load(object sender, EventArgs e)
        {
            LoadHRData();
            SetupHRGridView();
        }

        private void LoadHRData()
        {
            try
            {
                // Загружаем данные из представления "Отдел кадров"
                this.отдел_кадровTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Отдел_кадров);
                отдел_кадровDataGridView.DataSource = отдел_кадровBindingSource;

                // Привязываем BindingNavigator для навигации по записям
                if (отдел_кадровBindingNavigator != null)
                    отдел_кадровBindingNavigator.BindingSource = отдел_кадровBindingSource;

                // Заголовок
                this.Text = "Отдел кадров";
                lblTitle.Text = "Отдел кадров";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void SetupHRGridView()
        {
            // Скрываем поля связи (Код сотрудника, Код должности, Код звания)
            foreach (DataGridViewColumn col in отдел_кадровDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            отдел_кадровDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            отдел_кадровDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите ФИО для поиска:", "Поиск сотрудников", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < отдел_кадровBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)отдел_кадровBindingSource[i];
                    string fio = row["ФИО"].ToString();
                    if (fio.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    отдел_кадровBindingSource.Position = foundIndex;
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
            string field = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите поле для фильтрации (ФИО, Наименование должности):", "Фильтр", "ФИО");
            string value = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите значение для фильтрации:", "Фильтр", "");

            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
            {
                // Используем квадратные скобки для полей с пробелами
                отдел_кадровBindingSource.Filter = $"[{field}] LIKE '%{value}%'";
                int count = отдел_кадровBindingSource.Count;
                MessageBox.Show($"Найдено записей: {count}", "Результат фильтрации",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ========== СБРОС ФИЛЬТРА ==========
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            отдел_кадровBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            HRReportForm reportForm = new HRReportForm();
            reportForm.ShowDialog();
        }

        // ========== ГИСТОГРАММА ==========
        private void button1_Click(object sender, EventArgs e)
        {
            HRChartForm chartForm = new HRChartForm();
            chartForm.ShowDialog();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Обязательные методы для дизайнера
        private void отдел_кадровDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void отдел_кадровBindingNavigator_RefreshItems(object sender, EventArgs e) { }
    }
}