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
    public partial class DriversReportForm : Form
    {
        public DriversReportForm()
        {
            InitializeComponent();
        }

        private void водителиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.водителиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet1);
        }

        private void DriversReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.водителиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Водители);
                водителиDataGridView.DataSource = водителиBindingSource;

                int rowCount = водителиBindingSource.Count;
                this.Text = $"Отчёт: Водители ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Водители (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in водителиDataGridView.Columns)
            {
                if (col.HeaderText == "Код водителя" ||      // первичный ключ
                    col.HeaderText == "Код сотрудника")      // внешний ключ (связь)
                {
                    col.Visible = false;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            водителиDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            водителиDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            водителиDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            водителиDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            водителиDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            водителиDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            водителиDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            водителиDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            водителиDataGridView.ReadOnly = true;
            водителиDataGridView.AllowUserToAddRows = false;
            водителиDataGridView.AllowUserToDeleteRows = false;
            водителиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            водителиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void водителиDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Не используется
        }

        private void водителиBindingNavigator_RefreshItems(object sender, EventArgs e)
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
    }
}