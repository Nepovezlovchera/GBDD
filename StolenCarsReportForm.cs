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
    public partial class StolenCarsReportForm : Form
    {
        public StolenCarsReportForm()
        {
            InitializeComponent();
        }

        private void автомобили_в_угонеBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.автомобили_в_угонеBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.gIBDD_variant_22DataSet1);
        }

        private void StolenCarsReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.автомобили_в_угонеTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Автомобили_в_угоне);
                автомобили_в_угонеDataGridView.DataSource = автомобили_в_угонеBindingSource;

                int rowCount = автомобили_в_угонеBindingSource.Count;
                this.Text = $"Отчёт: Автомобили в угоне ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Автомобили в угоне (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in автомобили_в_угонеDataGridView.Columns)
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
            автомобили_в_угонеDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            автомобили_в_угонеDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            автомобили_в_угонеDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            автомобили_в_угонеDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            автомобили_в_угонеDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            автомобили_в_угонеDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            автомобили_в_угонеDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            автомобили_в_угонеDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            автомобили_в_угонеDataGridView.ReadOnly = true;
            автомобили_в_угонеDataGridView.AllowUserToAddRows = false;
            автомобили_в_угонеDataGridView.AllowUserToDeleteRows = false;
            автомобили_в_угонеDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            автомобили_в_угонеDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void автомобили_в_угонеBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void автомобили_в_угонеDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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