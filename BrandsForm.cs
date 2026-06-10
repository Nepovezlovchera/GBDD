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
    public partial class BrandsForm : Form
    {
        public BrandsForm()
        {
            InitializeComponent();
        }

        private void марки_автомобилейBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.марки_автомобилейBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet1);
        }

        private void BrandsForm_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupGridView();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем данные
                this.марки_автомобилейTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Марки_автомобилей);
                марки_автомобилейDataGridView.DataSource = марки_автомобилейBindingSource;
                this.Text = "Марки автомобилей";
                lblTitle.Text = "Марки автомобилей";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Пункт 15: Скрываем первичный ключ (Код марки)
            foreach (DataGridViewColumn col in марки_автомобилейDataGridView.Columns)
            {
                if (col.HeaderText == "Код марки")
                {
                    col.Visible = false;
                    break;
                }
            }

            марки_автомобилейDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            марки_автомобилейDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void марки_автомобилейBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void марки_автомобилейDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            BrandsReportForm reportForm = new BrandsReportForm();
            reportForm.ShowDialog();
        }

        // ========== ТАБЛИЧНАЯ ФОРМА ==========
        private void btnTableView_Click(object sender, EventArgs e)
        {
            BrandsTableViewForm tableViewForm = new BrandsTableViewForm();
            tableViewForm.Show();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}