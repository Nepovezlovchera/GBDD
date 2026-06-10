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
    public partial class StolenListReportForm : Form
    {
        public StolenListReportForm()
        {
            InitializeComponent();
        }

        private void StolenListReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные из представления "Список угонов"
                this.список_угоновTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Список_угонов);
                список_угоновDataGridView.DataSource = список_угоновBindingSource;

                int rowCount = список_угоновBindingSource.Count;
                this.Text = $"Отчёт: Список угонов ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Список угонов (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in список_угоновDataGridView.Columns)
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
            список_угоновDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            список_угоновDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            список_угоновDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            список_угоновDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            список_угоновDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            список_угоновDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            список_угоновDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            список_угоновDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            список_угоновDataGridView.ReadOnly = true;
            список_угоновDataGridView.AllowUserToAddRows = false;
            список_угоновDataGridView.AllowUserToDeleteRows = false;
            список_угоновDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            список_угоновDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void список_угоновBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void список_угоновDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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