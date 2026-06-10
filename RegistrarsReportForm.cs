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
    public partial class RegistrarsReportForm : Form
    {
        public RegistrarsReportForm()
        {
            InitializeComponent();
        }

        private void RegistrarsReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.фильтр_сотрудники_регистраторыTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_сотрудники_регистраторы);

                int rowCount = фильтр_сотрудники_регистраторыBindingSource.Count;
                this.Text = $"Отчёт: Регистраторы ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Регистраторы (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in фильтр_сотрудники_регистраторыDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            фильтр_сотрудники_регистраторыDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            фильтр_сотрудники_регистраторыDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            фильтр_сотрудники_регистраторыDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            фильтр_сотрудники_регистраторыDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            фильтр_сотрудники_регистраторыDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            фильтр_сотрудники_регистраторыDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            фильтр_сотрудники_регистраторыDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            фильтр_сотрудники_регистраторыDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            фильтр_сотрудники_регистраторыDataGridView.ReadOnly = true;
            фильтр_сотрудники_регистраторыDataGridView.AllowUserToAddRows = false;
            фильтр_сотрудники_регистраторыDataGridView.AllowUserToDeleteRows = false;
            фильтр_сотрудники_регистраторыDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_сотрудники_регистраторыDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void фильтр_сотрудники_регистраторыBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void фильтр_сотрудники_регистраторыDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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