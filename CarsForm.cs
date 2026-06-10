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
    public partial class CarsForm : Form
    {
        public CarsForm()
        {
            InitializeComponent();
        }

        private void автомобилиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.автомобилиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet1);
        }

        private void CarsForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "gIBDD_variant_22DataSet1.Сотрудники". При необходимости она может быть перемещена или удалена.
            this.сотрудникиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Сотрудники);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "gIBDD_variant_22DataSet1.Водители". При необходимости она может быть перемещена или удалена.
            this.водителиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Водители);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "gIBDD_variant_22DataSet1.Марки_автомобилей". При необходимости она может быть перемещена или удалена.
            this.марки_автомобилейTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Марки_автомобилей);
            LoadData();
            SetupGridView();
            LoadComboBoxData();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем данные
                this.автомобилиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Автомобили);
                автомобилиDataGridView.DataSource = автомобилиBindingSource;
                this.Text = "Автомобили";
                lblTitle.Text = "Автомобили";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Скрываем первичный ключ (Код автомобиля)
            foreach (DataGridViewColumn col in автомобилиDataGridView.Columns)
            {
                if (col.HeaderText == "Код автомобиля")
                {
                    col.Visible = false;
                    break;
                }
            }

            автомобилиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            автомобилиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadComboBoxData()
        {
            try
            {
                // Загружаем справочники для выпадающих списков
                this.марки_автомобилейTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Марки_автомобилей);
                this.водителиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Водители);
                this.сотрудникиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Сотрудники);

                // Скрываем старые столбцы с кодами
                foreach (DataGridViewColumn col in автомобилиDataGridView.Columns)
                {
                    if (col.HeaderText == "Код марки" ||
                        col.HeaderText == "Код водителя" ||
                        col.HeaderText == "Код сотрудника")
                    {
                        col.Visible = false;
                    }
                }

                // Добавляем выпадающий список для Марки
                AddComboBoxColumn("Марка", "марки_автомобилейBindingSource", "Наименование", "Код марки", "Код марки");

                // Добавляем выпадающий список для Водителя
                AddComboBoxColumn("Водитель", "водителиBindingSource", "ФИО", "Код водителя", "Код водителя");

                // Добавляем выпадающий список для Сотрудника (кто зарегистрировал)
                AddComboBoxColumn("Сотрудник", "сотрудникиBindingSource", "ФИО", "Код сотрудника", "Код сотрудника");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка настройки выпадающих списков: " + ex.Message);
            }
        }

        private void AddComboBoxColumn(string headerText, string bindingSourceName, string displayMember, string valueMember, string dataPropertyName)
        {
            DataGridViewComboBoxColumn cmbColumn = new DataGridViewComboBoxColumn();
            cmbColumn.Name = headerText;
            cmbColumn.HeaderText = headerText;
            cmbColumn.DataPropertyName = dataPropertyName;

            // Находим нужный BindingSource
            switch (bindingSourceName)
            {
                case "марки_автомобилейBindingSource":
                    cmbColumn.DataSource = марки_автомобилейBindingSource;
                    break;
                case "водителиBindingSource":
                    cmbColumn.DataSource = водителиBindingSource;
                    break;
                case "сотрудникиBindingSource":
                    cmbColumn.DataSource = сотрудникиBindingSource;
                    break;
            }

            cmbColumn.DisplayMember = displayMember;
            cmbColumn.ValueMember = valueMember;
            cmbColumn.FlatStyle = FlatStyle.Flat;

            автомобилиDataGridView.Columns.Add(cmbColumn);
        }

        private void автомобилиBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void автомобилиDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            CarsReportForm reportForm = new CarsReportForm();
            reportForm.ShowDialog();
        }

        // ========== ТАБЛИЧНАЯ ФОРМА ==========
        private void btnTableView_Click(object sender, EventArgs e)
        {
            CarsTableViewForm tableViewForm = new CarsTableViewForm();
            tableViewForm.Show();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}