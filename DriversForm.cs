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
    public partial class DriversForm : Form
    {
        public DriversForm()
        {
            InitializeComponent();
        }

        private void водителиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.водителиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet1);
        }

        private void DriversForm_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupGridView();
            LoadComboBoxData();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем данные
                this.водителиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Водители);
                водителиDataGridView.DataSource = водителиBindingSource;
                this.Text = "Водители";
                lblTitle.Text = "Водители";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void SetupGridView()
        {
            // Скрываем первичный ключ (Код водителя)
            foreach (DataGridViewColumn col in водителиDataGridView.Columns)
            {
                if (col.HeaderText == "Код водителя")
                {
                    col.Visible = false;
                    break;
                }
            }

            водителиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            водителиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadComboBoxData()
        {
            try
            {
                // Загружаем данные о сотрудниках для выпадающего списка
                this.сотрудникиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Сотрудники);

                // Скрываем старый столбец "Код сотрудника"
                foreach (DataGridViewColumn col in водителиDataGridView.Columns)
                {
                    if (col.HeaderText == "Код сотрудника")
                    {
                        col.Visible = false;
                        break;
                    }
                }

                // Добавляем новый столбец с выпадающим списком
                DataGridViewComboBoxColumn cmbColumn = new DataGridViewComboBoxColumn();
                cmbColumn.Name = "Сотрудник";
                cmbColumn.HeaderText = "Сотрудник";
                cmbColumn.DataPropertyName = "Код сотрудника";
                cmbColumn.DataSource = сотрудникиBindingSource;
                cmbColumn.DisplayMember = "ФИО";
                cmbColumn.ValueMember = "Код сотрудника";
                cmbColumn.FlatStyle = FlatStyle.Flat;

                водителиDataGridView.Columns.Add(cmbColumn);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка настройки выпадающего списка: " + ex.Message);
            }
        }

        private void водителиBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void водителиDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }

        // ========== ОТЧЁТ ==========
        private void btnReport_Click(object sender, EventArgs e)
        {
            DriversReportForm reportForm = new DriversReportForm();
            reportForm.ShowDialog();
        }

        // ========== ТАБЛИЧНАЯ ФОРМА ==========
        private void btnTableView_Click(object sender, EventArgs e)
        {
            DriversTableViewForm tableViewForm = new DriversTableViewForm();
            tableViewForm.Show();
        }

        // ========== ЗАКРЫТИЕ ==========
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}