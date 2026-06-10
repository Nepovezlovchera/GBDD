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
    public partial class PositionsForm : Form
    {
        public PositionsForm()
        {
            InitializeComponent();
        }

        private void должностиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.должностиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet);
        }

        private void PositionsForm_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupGridView();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем данные
                this.должностиTableAdapter.Fill(this.gIBDD_variant_22DataSet.Должности);
                должностиDataGridView.DataSource = должностиBindingSource;
                this.Text = "Должности";
                lblTitle.Text = "Должности";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Способ 1: Скрываем по имени столбца
            if (должностиDataGridView.Columns["Код_должности"] != null)
                должностиDataGridView.Columns["Код_должности"].Visible = false;

            // Способ 2: Скрываем по заголовку "Код должности" (более надёжный)
            foreach (DataGridViewColumn col in должностиDataGridView.Columns)
            {
                if (col.HeaderText == "Код должности")
                {
                    col.Visible = false;
                    break;
                }
            }

            должностиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            должностиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        // Кнопка "Отчёт"
        private void btnReport_Click(object sender, EventArgs e)
        {
            PositionsReportForm reportForm = new PositionsReportForm();
            reportForm.ShowDialog();
        }

        // Кнопка "Табличная форма"
        private void btnTableView_Click(object sender, EventArgs e)
        {
            PositionsTableViewForm tableViewForm = new PositionsTableViewForm();
            tableViewForm.Show();
        }

        // Кнопка "Закрыть"
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}