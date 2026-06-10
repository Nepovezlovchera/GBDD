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
    public partial class EmployeesReportForm : Form
    {
        public EmployeesReportForm()
        {
            InitializeComponent();
        }

        private void сотрудникиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.сотрудникиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet);
        }

        private void EmployeesReportForm_Load(object sender, EventArgs e)
        {
            // Загружаем данные
            this.сотрудникиTableAdapter.Fill(this.gIBDD_variant_22DataSet.Сотрудники);

            // Настраиваем внешний вид отчёта
            SetupReportGridView();

            // Обновляем заголовок с количеством записей
            int rowCount = сотрудникиBindingSource.Count;
            this.Text = $"Отчёт: Сотрудники (записей: {rowCount})";
            lblTitle.Text = $"Отчёт: Сотрудники (всего: {rowCount})";
        }

        private void SetupReportGridView()
        {
            // Пункт 22: Скрываем поля связи (по заголовкам столбцов)
            foreach (DataGridViewColumn col in сотрудникиDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            сотрудникиDataGridView.EnableHeadersVisualStyles = false;
            сотрудникиDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            сотрудникиDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            сотрудникиDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            сотрудникиDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            сотрудникиDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;
            сотрудникиDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            сотрудникиDataGridView.GridColor = Color.Black;
            сотрудникиDataGridView.ReadOnly = true;
            сотрудникиDataGridView.AllowUserToAddRows = false;
            сотрудникиDataGridView.AllowUserToDeleteRows = false;
            сотрудникиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            сотрудникиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void сотрудникиDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        // Кнопка "Закрыть"
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}