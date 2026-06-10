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
    public partial class BrandsReportForm : Form
    {
        public BrandsReportForm()
        {
            InitializeComponent();
        }

        private void марки_автомобилейBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.марки_автомобилейBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet1);
        }

        private void BrandsReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.марки_автомобилейTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Марки_автомобилей);
                марки_автомобилейDataGridView.DataSource = марки_автомобилейBindingSource;

                int rowCount = марки_автомобилейBindingSource.Count;
                this.Text = $"Отчёт: Марки автомобилей ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Марки автомобилей (всего: {rowCount})";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupReportGridView()
        {
            // Пункт 22: Скрываем поля связи (первичный ключ)
            foreach (DataGridViewColumn col in марки_автомобилейDataGridView.Columns)
            {
                if (col.HeaderText == "Код марки")
                {
                    col.Visible = false;
                    break;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            марки_автомобилейDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            марки_автомобилейDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            марки_автомобилейDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            марки_автомобилейDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            марки_автомобилейDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            марки_автомобилейDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            марки_автомобилейDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            марки_автомобилейDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            марки_автомобилейDataGridView.ReadOnly = true;
            марки_автомобилейDataGridView.AllowUserToAddRows = false;
            марки_автомобилейDataGridView.AllowUserToDeleteRows = false;
            марки_автомобилейDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            марки_автомобилейDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void марки_автомобилейBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void марки_автомобилейDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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