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
    public partial class CarsTONotPassedReportForm : Form
    {
        public CarsTONotPassedReportForm()
        {
            InitializeComponent();
        }

        private void CarsTONotPassedReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.фильтр_автомобили_ТО_не_пройденTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_автомобили_ТО_не_пройден);

                int rowCount = фильтр_автомобили_ТО_не_пройденBindingSource.Count;
                this.Text = $"Отчёт: Автомобили - ТО не пройден ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Автомобили - ТО не пройден (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in фильтр_автомобили_ТО_не_пройденDataGridView.Columns)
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
            фильтр_автомобили_ТО_не_пройденDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            фильтр_автомобили_ТО_не_пройденDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            фильтр_автомобили_ТО_не_пройденDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            фильтр_автомобили_ТО_не_пройденDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            фильтр_автомобили_ТО_не_пройденDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            фильтр_автомобили_ТО_не_пройденDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            фильтр_автомобили_ТО_не_пройденDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            фильтр_автомобили_ТО_не_пройденDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            фильтр_автомобили_ТО_не_пройденDataGridView.ReadOnly = true;
            фильтр_автомобили_ТО_не_пройденDataGridView.AllowUserToAddRows = false;
            фильтр_автомобили_ТО_не_пройденDataGridView.AllowUserToDeleteRows = false;
            фильтр_автомобили_ТО_не_пройденDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_автомобили_ТО_не_пройденDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void фильтр_автомобили_ТО_не_пройденBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void фильтр_автомобили_ТО_не_пройденDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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