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
    public partial class LieutenantColonelsReportForm : Form
    {
        public LieutenantColonelsReportForm()
        {
            InitializeComponent();
        }

        private void LieutenantColonelsReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
            SetupReportGridView();
        }

        private void LoadReportData()
        {
            try
            {
                // Загружаем данные
                this.фильр_сотрудники_подполковникиTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Фильр_сотрудники_подполковники);

                int rowCount = фильр_сотрудники_подполковникиBindingSource.Count;
                this.Text = $"Отчёт: Подполковники ({rowCount} записей)";
                lblTitle.Text = $"Отчёт: Подполковники (всего: {rowCount})";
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
            foreach (DataGridViewColumn col in фильр_сотрудники_подполковникиDataGridView.Columns)
            {
                if (col.HeaderText == "Код сотрудника" ||
                    col.HeaderText == "Код должности" ||
                    col.HeaderText == "Код звания")
                {
                    col.Visible = false;
                }
            }

            // Пункт 23: Выделение цветом и рамкой
            фильр_сотрудники_подполковникиDataGridView.EnableHeadersVisualStyles = false;

            // Стиль заголовков столбцов
            фильр_сотрудники_подполковникиDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            фильр_сотрудники_подполковникиDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            фильр_сотрудники_подполковникиDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Пункт 23: Чередование цветов строк (белый / светло-жёлтый)
            фильр_сотрудники_подполковникиDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            фильр_сотрудники_подполковникиDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;

            // Пункт 23: Рамка для каждой ячейки
            фильр_сотрудники_подполковникиDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            фильр_сотрудники_подполковникиDataGridView.GridColor = Color.Black;

            // Настройки для отчёта (только чтение)
            фильр_сотрудники_подполковникиDataGridView.ReadOnly = true;
            фильр_сотрудники_подполковникиDataGridView.AllowUserToAddRows = false;
            фильр_сотрудники_подполковникиDataGridView.AllowUserToDeleteRows = false;
            фильр_сотрудники_подполковникиDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            фильр_сотрудники_подполковникиDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // Не используется
        }

        private void фильр_сотрудники_подполковникиBindingNavigator_RefreshItems(object sender, EventArgs e)
        {
            // Не используется
        }

        private void фильр_сотрудники_подполковникиDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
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