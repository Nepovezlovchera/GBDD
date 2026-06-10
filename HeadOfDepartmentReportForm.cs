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
    public partial class HeadOfDepartmentReportForm : Form
    {
        public HeadOfDepartmentReportForm()
        {
            InitializeComponent();
        }

        private void HeadOfDepartmentReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.фильтр_сотрудники_начальник_отделенияTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_сотрудники_начальник_отделения);

                int rowCount = фильтр_сотрудники_начальник_отделенияBindingSource.Count;
                this.Text = $"Отчёт: Начальник отделения ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Начальник отделения (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in фильтр_сотрудники_начальник_отделенияDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            фильтр_сотрудники_начальник_отделенияDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            фильтр_сотрудники_начальник_отделенияDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            фильтр_сотрудники_начальник_отделенияDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            фильтр_сотрудники_начальник_отделенияDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            фильтр_сотрудники_начальник_отделенияDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            фильтр_сотрудники_начальник_отделенияDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            фильтр_сотрудники_начальник_отделенияDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            фильтр_сотрудники_начальник_отделенияDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            фильтр_сотрудники_начальник_отделенияDataGridView.ReadOnly = true;
            фильтр_сотрудники_начальник_отделенияDataGridView.AllowUserToAddRows = false;
            фильтр_сотрудники_начальник_отделенияDataGridView.AllowUserToDeleteRows = false;
            фильтр_сотрудники_начальник_отделенияDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_сотрудники_начальник_отделенияDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void фильтр_сотрудники_начальник_отделенияBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void фильтр_сотрудники_начальник_отделенияDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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