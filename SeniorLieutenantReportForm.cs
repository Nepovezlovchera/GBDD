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
    public partial class SeniorLieutenantReportForm : Form
    {
        public SeniorLieutenantReportForm()
        {
            InitializeComponent();
        }

        private void SeniorLieutenantReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.фильтр_сотрудники_старшие_лейтенантыTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильтр_сотрудники_старшие_лейтенанты);
                фильтр_сотрудники_старшие_лейтенантыDataGridView.DataSource = фильтр_сотрудники_старшие_лейтенантыBindingSource;

                int rowCount = фильтр_сотрудники_старшие_лейтенантыBindingSource.Count;
                this.Text = $"Отчёт: Старшие лейтенанты ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Старшие лейтенанты (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in фильтр_сотрудники_старшие_лейтенантыDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            фильтр_сотрудники_старшие_лейтенантыDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            фильтр_сотрудники_старшие_лейтенантыDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            фильтр_сотрудники_старшие_лейтенантыDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            фильтр_сотрудники_старшие_лейтенантыDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            фильтр_сотрудники_старшие_лейтенантыDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            фильтр_сотрудники_старшие_лейтенантыDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            фильтр_сотрудники_старшие_лейтенантыDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            фильтр_сотрудники_старшие_лейтенантыDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            фильтр_сотрудники_старшие_лейтенантыDataGridView.ReadOnly = true;
            фильтр_сотрудники_старшие_лейтенантыDataGridView.AllowUserToAddRows = false;
            фильтр_сотрудники_старшие_лейтенантыDataGridView.AllowUserToDeleteRows = false;
            фильтр_сотрудники_старшие_лейтенантыDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильтр_сотрудники_старшие_лейтенантыDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void фильтр_сотрудники_старшие_лейтенантыBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void фильтр_сотрудники_старшие_лейтенантыDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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