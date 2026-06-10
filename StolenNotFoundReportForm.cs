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
    public partial class StolenNotFoundReportForm : Form
    {
        public StolenNotFoundReportForm()
        {
            InitializeComponent();
        }

        private void StolenNotFoundReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.фильтр_угоны_не_найденныеTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_угоны_не_найденные);

                int rowCount = фильтр_угоны_не_найденныеBindingSource.Count;
                this.Text = $"Отчёт: Угоны - Не найденные ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Угоны - Не найденные (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in фильтр_угоны_не_найденныеDataGridView.Columns)
            {
                if (col.HeaderText == "Код угона" ||
                    col.HeaderText == "Код автомобиля" ||
                    col.HeaderText == "Код водителя" ||
                    col.HeaderText == "Код сотрудника")
                {
                    col.Visible = false;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            фильтр_угоны_не_найденныеDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            фильтр_угоны_не_найденныеDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            фильтр_угоны_не_найденныеDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            фильтр_угоны_не_найденныеDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            фильтр_угоны_не_найденныеDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            фильтр_угоны_не_найденныеDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            фильтр_угоны_не_найденныеDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            фильтр_угоны_не_найденныеDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            фильтр_угоны_не_найденныеDataGridView.ReadOnly = true;
            фильтр_угоны_не_найденныеDataGridView.AllowUserToAddRows = false;
            фильтр_угоны_не_найденныеDataGridView.AllowUserToDeleteRows = false;
            фильтр_угоны_не_найденныеDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_угоны_не_найденныеDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void фильтр_угоны_не_найденныеBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void фильтр_угоны_не_найденныеDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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