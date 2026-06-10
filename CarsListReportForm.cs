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
    public partial class CarsListReportForm : Form
    {
        public CarsListReportForm()
        {
            InitializeComponent();
        }

        private void CarsListReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные из представления "Список автомобилей"
                this.список_автомобилейTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Список_автомобилей);
                список_автомобилейDataGridView.DataSource = список_автомобилейBindingSource;

                int rowCount = список_автомобилейBindingSource.Count;
                this.Text = $"Отчёт: Список автомобилей ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Список автомобилей (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in список_автомобилейDataGridView.Columns)
            {
                if (col.HeaderText == "Код автомобиля" ||
                    col.HeaderText == "Код марки" ||
                    col.HeaderText == "Код водителя" ||
                    col.HeaderText == "Код сотрудника")
                {
                    col.Visible = false;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            список_автомобилейDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            список_автомобилейDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            список_автомобилейDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            список_автомобилейDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            список_автомобилейDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            список_автомобилейDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            список_автомобилейDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            список_автомобилейDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            список_автомобилейDataGridView.ReadOnly = true;
            список_автомобилейDataGridView.AllowUserToAddRows = false;
            список_автомобилейDataGridView.AllowUserToDeleteRows = false;
            список_автомобилейDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            список_автомобилейDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void список_автомобилейBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void список_автомобилейDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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