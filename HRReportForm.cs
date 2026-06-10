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
    public partial class HRReportForm : Form
    {
        public HRReportForm()
        {
            InitializeComponent();
        }

        private void HRReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные из представления "Отдел кадров"
                this.отдел_кадровTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Отдел_кадров);
                отдел_кадровDataGridView.DataSource = отдел_кадровBindingSource;

                int rowCount = отдел_кадровBindingSource.Count;
                this.Text = $"Отчёт: Отдел кадров ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Отдел кадров (всего: {rowCount})";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupReportGridView()
        {
            // Пункт 22: Скрываем поля связи
            foreach (DataGridViewColumn col in отдел_кадровDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            отдел_кадровDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            отдел_кадровDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            отдел_кадровDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            отдел_кадровDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            отдел_кадровDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            отдел_кадровDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            отдел_кадровDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            отдел_кадровDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            отдел_кадровDataGridView.ReadOnly = true;
            отдел_кадровDataGridView.AllowUserToAddRows = false;
            отдел_кадровDataGridView.AllowUserToDeleteRows = false;
            отдел_кадровDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            отдел_кадровDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void отдел_кадровBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void отдел_кадровDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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