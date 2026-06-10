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
    public partial class RanksReportForm : Form
    {
        public RanksReportForm()
        {
            InitializeComponent();
        }

        private void RanksReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.званияTableAdapter.Fill(this.gIBDD_variant_22DataSet.Звания);
                званияDataGridView.DataSource = званияBindingSource;

                // Количество записей
                int rowCount = званияBindingSource.Count;
                this.Text = $"Отчёт: Звания ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Звания (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in званияDataGridView.Columns)
            {
                if (col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                    break;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            званияDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            званияDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            званияDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            званияDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            званияDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            званияDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            званияDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            званияDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            званияDataGridView.ReadOnly = true;
            званияDataGridView.AllowUserToAddRows = false;
            званияDataGridView.AllowUserToDeleteRows = false;
            званияDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            званияDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void званияBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.званияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet);
        }

        private void званияBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.званияBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet);
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void званияBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        // Кнопка "Закрыть"
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void званияDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }
    }
}