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
    public partial class CarsOwnerShevtsovReportForm : Form
    {
        public CarsOwnerShevtsovReportForm()
        {
            InitializeComponent();
        }

        private void CarsOwnerShevtsovReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.фильтр_автомобили_владельца_ШевцовTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_автомобили_владельца_Шевцов);

                int rowCount = фильтр_автомобили_владельца_ШевцовBindingSource.Count;
                this.Text = $"Отчёт: Автомобили - Шевцов ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Автомобили - Шевцов (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in фильтр_автомобили_владельца_ШевцовDataGridView.Columns)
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
            фильтр_автомобили_владельца_ШевцовDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            фильтр_автомобили_владельца_ШевцовDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            фильтр_автомобили_владельца_ШевцовDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            фильтр_автомобили_владельца_ШевцовDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            фильтр_автомобили_владельца_ШевцовDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            фильтр_автомобили_владельца_ШевцовDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            фильтр_автомобили_владельца_ШевцовDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            фильтр_автомобили_владельца_ШевцовDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            фильтр_автомобили_владельца_ШевцовDataGridView.ReadOnly = true;
            фильтр_автомобили_владельца_ШевцовDataGridView.AllowUserToAddRows = false;
            фильтр_автомобили_владельца_ШевцовDataGridView.AllowUserToDeleteRows = false;
            фильтр_автомобили_владельца_ШевцовDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_автомобили_владельца_ШевцовDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void фильтр_автомобили_владельца_ШевцовBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void фильтр_автомобили_владельца_ШевцовDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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