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
    public partial class InspectorsReportForm : Form
    {
        public InspectorsReportForm()
        {
            InitializeComponent();
        }

        private void InspectorsReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.фильтр_сотрудники_инспекторы_ДПСTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_сотрудники_инспекторы_ДПС);

                int rowCount = фильтр_сотрудники_инспекторы_ДПСBindingSource.Count;
                this.Text = $"Отчёт: Инспекторы ДПС ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Инспекторы ДПС (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in фильтр_сотрудники_инспекторы_ДПСDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            фильтр_сотрудники_инспекторы_ДПСDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            фильтр_сотрудники_инспекторы_ДПСDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            фильтр_сотрудники_инспекторы_ДПСDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            фильтр_сотрудники_инспекторы_ДПСDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            фильтр_сотрудники_инспекторы_ДПСDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            фильтр_сотрудники_инспекторы_ДПСDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            фильтр_сотрудники_инспекторы_ДПСDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            фильтр_сотрудники_инспекторы_ДПСDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            фильтр_сотрудники_инспекторы_ДПСDataGridView.ReadOnly = true;
            фильтр_сотрудники_инспекторы_ДПСDataGridView.AllowUserToAddRows = false;
            фильтр_сотрудники_инспекторы_ДПСDataGridView.AllowUserToDeleteRows = false;
            фильтр_сотрудники_инспекторы_ДПСDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_сотрудники_инспекторы_ДПСDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void фильтр_сотрудники_инспекторы_ДПСDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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