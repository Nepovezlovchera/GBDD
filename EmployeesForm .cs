using System;
using System.Data;
using System.Windows.Forms;

namespace GBDD
{
    public partial class EmployeesForm : Form
    {
        public EmployeesForm()
        {
            InitializeComponent();
        }

        private void EmployeesForm_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupGridView();
            LoadComboBoxData();
        }

        private void LoadData()
        {
            try
            {
                this.сотрудникиTableAdapter.Fill(this.gIBDD_variant_22DataSet.Сотрудники);
                сотрудникиDataGridView.DataSource = сотрудникиBindingSource;
                this.Text = "Таблица: Сотрудники";
                lblTitle.Text = "Сотрудники";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки сотрудников: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Скрываем первичный ключ
            if (сотрудникиDataGridView.Columns["dataGridViewTextBoxColumn1"] != null)
            {
                сотрудникиDataGridView.Columns["dataGridViewTextBoxColumn1"].Visible = false;
            }

            сотрудникиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            сотрудникиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadComboBoxData()
        {
            try
            {
                // Загружаем справочники
                this.должностиTableAdapter.Fill(this.gIBDD_variant_22DataSet.Должности);
                this.званияTableAdapter.Fill(this.gIBDD_variant_22DataSet.Звания);

                // Скрываем старые столбцы с кодами
                if (сотрудникиDataGridView.Columns["dataGridViewTextBoxColumn8"] != null)
                {
                    сотрудникиDataGridView.Columns["dataGridViewTextBoxColumn8"].Visible = false;
                }
                if (сотрудникиDataGridView.Columns["dataGridViewTextBoxColumn9"] != null)
                {
                    сотрудникиDataGridView.Columns["dataGridViewTextBoxColumn9"].Visible = false;
                }

                // Добавляем новые столбцы с выпадающими списками
                AddComboBoxColumn("Должности", "Код должности", "Наименование должности", "Должность", "Код должности");
                AddComboBoxColumn("Звания", "Код звания", "Наименование", "Звание", "Код звания");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка настройки выпадающих списков: " + ex.Message);
            }
        }

        private void AddComboBoxColumn(string tableName, string valueMember, string displayMember, string headerText, string dataPropertyName)
        {
            DataTable lookupTable = this.gIBDD_variant_22DataSet.Tables[tableName];
            if (lookupTable == null || lookupTable.Rows.Count == 0)
            {
                MessageBox.Show($"Таблица '{tableName}' пуста или не загружена!");
                return;
            }

            DataGridViewComboBoxColumn cmbColumn = new DataGridViewComboBoxColumn();
            cmbColumn.Name = headerText;
            cmbColumn.HeaderText = headerText;
            cmbColumn.DataPropertyName = dataPropertyName;
            cmbColumn.DataSource = lookupTable;
            cmbColumn.DisplayMember = displayMember;
            cmbColumn.ValueMember = valueMember;
            cmbColumn.FlatStyle = FlatStyle.Flat;

            сотрудникиDataGridView.Columns.Add(cmbColumn);
        }

        // ========== СОРТИРОВКА ==========
        private void сотрудникиDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = сотрудникиDataGridView.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            if (сотрудникиBindingSource.Sort == $"{columnName} ASC")
                сотрудникиBindingSource.Sort = $"{columnName} DESC";
            else
                сотрудникиBindingSource.Sort = $"{columnName} ASC";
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

        // ========== ТАБЛИЧНАЯ ФОРМА ==========
        private void btnTableView_Click(object sender, EventArgs e)
        {
            EmployeesTableViewForm employeesTableViewForm = new EmployeesTableViewForm();
            employeesTableViewForm.ShowDialog();
        }

        private void сотрудникиDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}