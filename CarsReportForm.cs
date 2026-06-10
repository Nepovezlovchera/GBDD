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
    public partial class CarsReportForm : Form
    {
        public CarsReportForm()
        {
            InitializeComponent();
        }

        private void CarsReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.автомобилиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Автомобили);
                автомобилиDataGridView.DataSource = автомобилиBindingSource;

                int rowCount = автомобилиBindingSource.Count;
                this.Text = $"Отчёт: Автомобили ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Автомобили (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in автомобилиDataGridView.Columns)
            {
                if (col.HeaderText == "Код автомобиля" ||   // первичный ключ
                    col.HeaderText == "Код марки" ||        // внешний ключ
                    col.HeaderText == "Код водителя" ||     // внешний ключ
                    col.HeaderText == "Код сотрудника")     // внешний ключ
                {
                    col.Visible = false;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            автомобилиDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            автомобилиDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            автомобилиDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            автомобилиDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            автомобилиDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            автомобилиDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            автомобилиDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            автомобилиDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            автомобилиDataGridView.ReadOnly = true;
            автомобилиDataGridView.AllowUserToAddRows = false;
            автомобилиDataGridView.AllowUserToDeleteRows = false;
            автомобилиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            автомобилиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void автомобилиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.автомобилиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet1);
        }

        private void автомобилиBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void автомобилиDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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