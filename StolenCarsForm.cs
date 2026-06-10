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
    public partial class StolenCarsForm : Form
    {
        public StolenCarsForm()
        {
            InitializeComponent();
        }

        private void автомобили_в_угонеBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.автомобили_в_угонеBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet1);
        }

        private void StolenCarsForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "gIBDD_variant_22DataSet1.Сотрудники". При необходимости она может быть перемещена или удалена.
            this.сотрудникиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Сотрудники);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "gIBDD_variant_22DataSet1.Водители". При необходимости она может быть перемещена или удалена.
            this.водителиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Водители);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "gIBDD_variant_22DataSet1.Водители". При необходимости она может быть перемещена или удалена.
            this.водителиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Водители);
            LoadData();
            SetupGridView();
            LoadComboBoxData();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем данные
                this.автомобили_в_угонеTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Автомобили_в_угоне);
                автомобили_в_угонеDataGridView.DataSource = автомобили_в_угонеBindingSource;
                this.Text = "Автомобили в угоне";
                lblTitle.Text = "Автомобили в угоне";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 15: Скрываем первичный ключ (Код угона)
            foreach (DataGridViewColumn col in автомобили_в_угонеDataGridView.Columns)
            {
                if (col.HeaderText == "Код угона")
                {
                    col.Visible = false;
                    break;
                }
            }

            автомобили_в_угонеDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            автомобили_в_угонеDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadComboBoxData()
        {
            try
            {
                // Загружаем справочники для выпадающих списков
                this.автомобилиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Автомобили);
                this.водителиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Водители);
                this.сотрудникиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Сотрудники);

                // Скрываем старые столбцы с кодами
                foreach (DataGridViewColumn col in автомобили_в_угонеDataGridView.Columns)
                {
                    if (col.HeaderText == "Код автомобиля" ||
                        col.HeaderText == "Код водителя" ||
                        col.HeaderText == "Код сотрудника")
                    {
                        col.Visible = false;
                    }
                }

                // Добавляем выпадающий список для автомобиля
                AddComboBoxColumn("Автомобиль", "автомобилиBindingSource", "Регистрационный номер", "Код автомобиля", "Код автомобиля");

                // Добавляем выпадающий список для водителя
                AddComboBoxColumn("Водитель", "водителиBindingSource", "ФИО", "Код водителя", "Код водителя");

                // Добавляем выпадающий список для сотрудника
                AddComboBoxColumn("Сотрудник (зарегистрировавший)", "сотрудникиBindingSource", "ФИО", "Код сотрудника", "Код сотрудника");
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
                case "автомобилиBindingSource":
                    cmbColumn.DataSource = автомобилиBindingSource;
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

            автомобили_в_угонеDataGridView.Columns.Add(cmbColumn);
        }

        private void автомобили_в_угонеBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void автомобили_в_угонеDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            StolenCarsReportForm reportForm = new StolenCarsReportForm();
            reportForm.ShowDialog();
        }

        // ========== ТАБЛИЧНАЯ ФОРМА ==========
        private void btnTableView_Click(object sender, EventArgs e)
        {
            StolenCarsTableViewForm tableViewForm = new StolenCarsTableViewForm();
            tableViewForm.Show();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}