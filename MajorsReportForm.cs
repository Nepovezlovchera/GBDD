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
    public partial class MajorsReportForm : Form
    {
        public MajorsReportForm()
        {
            InitializeComponent();
        }

        private void MajorsReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.фильтр_сотрудники_майорыTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_сотрудники_майоры);

                int rowCount = фильтр_сотрудники_майорыBindingSource.Count;
                this.Text = $"Отчёт: Майоры ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Майоры (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in фильтр_сотрудники_майорыDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            фильтр_сотрудники_майорыDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            фильтр_сотрудники_майорыDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            фильтр_сотрудники_майорыDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            фильтр_сотрудники_майорыDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            фильтр_сотрудники_майорыDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            фильтр_сотрудники_майорыDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            фильтр_сотрудники_майорыDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            фильтр_сотрудники_майорыDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            фильтр_сотрудники_майорыDataGridView.ReadOnly = true;
            фильтр_сотрудники_майорыDataGridView.AllowUserToAddRows = false;
            фильтр_сотрудники_майорыDataGridView.AllowUserToDeleteRows = false;
            фильтр_сотрудники_майорыDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_сотрудники_майорыDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void фильтр_сотрудники_майорыBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void фильтр_сотрудники_майорыDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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