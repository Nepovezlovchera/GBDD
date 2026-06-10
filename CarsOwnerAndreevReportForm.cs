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
    public partial class CarsOwnerAndreevReportForm : Form
    {
        public CarsOwnerAndreevReportForm()
        {
            InitializeComponent();
        }

        private void CarsOwnerAndreevReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.фильтр_автомобили_владельца_АндреевTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_автомобили_владельца_Андреев);

                int rowCount = фильтр_автомобили_владельца_АндреевBindingSource.Count;
                this.Text = $"Отчёт: Автомобили - Андреев ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Автомобили - Андреев (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in фильтр_автомобили_владельца_АндреевDataGridView.Columns)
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
            фильтр_автомобили_владельца_АндреевDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            фильтр_автомобили_владельца_АндреевDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            фильтр_автомобили_владельца_АндреевDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            фильтр_автомобили_владельца_АндреевDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            фильтр_автомобили_владельца_АндреевDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            фильтр_автомобили_владельца_АндреевDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            фильтр_автомобили_владельца_АндреевDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            фильтр_автомобили_владельца_АндреевDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            фильтр_автомобили_владельца_АндреевDataGridView.ReadOnly = true;
            фильтр_автомобили_владельца_АндреевDataGridView.AllowUserToAddRows = false;
            фильтр_автомобили_владельца_АндреевDataGridView.AllowUserToDeleteRows = false;
            фильтр_автомобили_владельца_АндреевDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_автомобили_владельца_АндреевDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void фильтр_автомобили_владельца_АндреевDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }

        // Кнопка "Закрыть"
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void фильтр_автомобили_владельца_АндреевBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }
    }
}