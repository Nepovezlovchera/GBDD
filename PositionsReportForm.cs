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
    public partial class PositionsReportForm : Form
    {
        public PositionsReportForm()
        {
            InitializeComponent();
        }

        private void должностиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.должностиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet);
        }

        private void PositionsReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.должностиTableAdapter.Fill(this.gIBDD_variant_22DataSet.Должности);
                должностиDataGridView.DataSource = должностиBindingSource;

                // Количество записей
                int rowCount = должностиBindingSource.Count;
                this.Text = $"Отчёт: Должности ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Должности (всего: {rowCount})";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupReportGridView()
        {
            // Пункт 22: Скрываем поле связи (первичный ключ) по заголовку
            foreach (DataGridViewColumn col in должностиDataGridView.Columns)
            {
                if (col.HeaderText == "Код должности")
                {
                    col.Visible = false;
                    break;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            должностиDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            должностиDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            должностиDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            должностиDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            должностиDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            должностиDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            должностиDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            должностиDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            должностиDataGridView.ReadOnly = true;
            должностиDataGridView.AllowUserToAddRows = false;
            должностиDataGridView.AllowUserToDeleteRows = false;
            должностиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            должностиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void должностиDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        // Кнопка "Закрыть"
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void должностиBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }
    }
}