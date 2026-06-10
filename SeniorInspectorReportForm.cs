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
    public partial class SeniorInspectorReportForm : Form
    {
        public SeniorInspectorReportForm()
        {
            InitializeComponent();
        }

        private void SeniorInspectorReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.фильтр_сотрудники_старший_инспекторTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_сотрудники_старший_инспектор);

                int rowCount = фильтр_сотрудники_старший_инспекторBindingSource.Count;
                this.Text = $"Отчёт: Старший инспектор ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Старший инспектор (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in фильтр_сотрудники_старший_инспекторDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            фильтр_сотрудники_старший_инспекторDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            фильтр_сотрудники_старший_инспекторDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            фильтр_сотрудники_старший_инспекторDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            фильтр_сотрудники_старший_инспекторDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            фильтр_сотрудники_старший_инспекторDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            фильтр_сотрудники_старший_инспекторDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            фильтр_сотрудники_старший_инспекторDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            фильтр_сотрудники_старший_инспекторDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            фильтр_сотрудники_старший_инспекторDataGridView.ReadOnly = true;
            фильтр_сотрудники_старший_инспекторDataGridView.AllowUserToAddRows = false;
            фильтр_сотрудники_старший_инспекторDataGridView.AllowUserToDeleteRows = false;
            фильтр_сотрудники_старший_инспекторDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_сотрудники_старший_инспекторDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void фильтр_сотрудники_старший_инспекторDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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