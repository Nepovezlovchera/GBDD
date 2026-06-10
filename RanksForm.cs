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
    public partial class RanksForm : Form
    {
        public RanksForm()
        {
            InitializeComponent();
        }

        private void званияBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.званияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet);
        }

        private void RanksForm_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupGridView();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем данные
                this.званияTableAdapter.Fill(this.gIBDD_variant_22DataSet.Звания);
                званияDataGridView.DataSource = званияBindingSource;
                this.Text = "Звания";
                lblTitle.Text = "Звания";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Способ 1: Скрываем по имени столбца (если знаем точное имя)
            if (званияDataGridView.Columns["Код_звания"] != null)
                званияDataGridView.Columns["Код_звания"].Visible = false;

            // Способ 2: Скрываем по заголовку "Код звания" (более надёжный)
            foreach (DataGridViewColumn col in званияDataGridView.Columns)
            {
                if (col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                    break;
                }
            }

            званияDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            званияDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        // Кнопка "Отчёт"
        private void btnReport_Click(object sender, EventArgs e)
        {
            RanksReportForm reportForm = new RanksReportForm();
            reportForm.ShowDialog();
        }

        // Кнопка "Табличная форма"
        private void btnTableView_Click(object sender, EventArgs e)
        {
            RanksTableViewForm tableViewForm = new RanksTableViewForm();
            tableViewForm.Show();
        }

        // Кнопка "Закрыть"
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void званияDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }

        private void званияBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }
    }
}