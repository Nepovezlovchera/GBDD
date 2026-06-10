using System;
using System.Data;
using System.Windows.Forms;

namespace GBDD
{
    public partial class EmployeesTableViewForm : Form
    {
        public EmployeesTableViewForm()
        {
            InitializeComponent();
            this.Load += EmployeesTableViewForm_Load;
        }

        private void EmployeesTableViewForm_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupGridView();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем данные
                this.сотрудникиTableAdapter.Fill(this.gIBDD_variant_22DataSet.Сотрудники);
                сотрудникиDataGridView.DataSource = сотрудникиBindingSource;

                // Привязываем BindingNavigator для навигации по записям
                if (bindingNavigator1 != null)
                    bindingNavigator1.BindingSource = сотрудникиBindingSource;

                // Заголовок
                this.Text = "Сотрудники";
                lblTitle.Text = "Сотрудники";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Скрываем первичный ключ (Код сотрудника)
            foreach (DataGridViewColumn col in сотрудникиDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника")
                {
                    col.Visible = false;
                    break;
                }
            }

            // Пункт 20: Скрываем поля связи (Код должности, Код звания)
            foreach (DataGridViewColumn col in сотрудникиDataGridView.Columns)
            {
                if (col.HeaderText == "Код должности" || col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            сотрудникиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            сотрудникиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ========== ПОИСК ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите ФИО для поиска:", "Поиск сотрудников", "");

            if (!string.IsNullOrEmpty(searchText))
            {
                int foundIndex = -1;
                for (int i = 0; i < сотрудникиBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)сотрудникиBindingSource[i];
                    string fio = row["ФИО"].ToString();
                    if (fio.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundIndex = i;
                        break;
                    }
                }

                if (foundIndex >= 0)
                {
                    сотрудникиBindingSource.Position = foundIndex;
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
                "Введите поле для фильтрации (ФИО, Пол, Адрес, Возраст):", "Фильтр", "ФИО");
            string value = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите значение для фильтрации:", "Фильтр", "");

            if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
            {
                сотрудникиBindingSource.Filter = $"{field} LIKE '%{value}%'";
                int count = сотрудникиBindingSource.Count;
                MessageBox.Show($"Найдено записей: {count}", "Результат фильтрации",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ========== СБРОС ФИЛЬТРА ==========
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            сотрудникиBindingSource.Filter = "";
            MessageBox.Show("Фильтр сброшен. Показаны все записи.", "Информация",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            EmployeesReportForm reportForm = new EmployeesReportForm();
            reportForm.ShowDialog();
        }


        private void bindingNavigator1_RefreshItems(object sender, EventArgs e) { }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            btnSearch_Click(sender, e);
        }

        private void btnFilter_Click_2(object sender, EventArgs e)
        {
            btnFilter_Click(sender, e);
        }

        private void btnClearFilter_Click_2(object sender, EventArgs e)
        {
            btnClearFilter_Click(sender, e);
        }
    }
}