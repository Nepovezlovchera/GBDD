using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GBDD
{
    public partial class HRChartForm : Form
    {
        public HRChartForm()
        {
            InitializeComponent();
            this.Load += HRChartForm_Load;
        }

        private void HRChartForm_Load(object sender, EventArgs e)
        {
            LoadChart();
        }

        private void LoadChart()
        {
            try
            {
                this.отдел_кадровTableAdapter.Fill(this.gIBDD_variant_22DataSet1.Отдел_кадров);

                chart1.Series.Clear();
                chart1.ChartAreas.Clear();

                ChartArea chartArea = new ChartArea();
                chartArea.AxisX.Title = "Сотрудники";
                chartArea.AxisX.TitleFont = new Font("Segoe UI", 12, FontStyle.Bold);
                chartArea.AxisY.Title = "Оклад (руб.)";
                chartArea.AxisY.TitleFont = new Font("Segoe UI", 12, FontStyle.Bold);
                chartArea.AxisX.Interval = 1;
                chartArea.AxisX.LabelStyle.Angle = -45;
                chartArea.AxisX.LabelStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                chartArea.AxisY.LabelStyle.Format = "N0";
                chartArea.AxisY.LabelStyle.Font = new Font("Segoe UI", 9);
                chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
                chartArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
                chartArea.AxisX.MajorGrid.Enabled = false;

                chart1.ChartAreas.Add(chartArea);

                Series series = new Series();
                series.Name = "Заработная плата";
                series.ChartType = SeriesChartType.Column;
                series.Color = Color.SteelBlue;
                series.BorderWidth = 2;
                series.ShadowOffset = 1;
                series.IsValueShownAsLabel = true;
                series.LabelFormat = "N0";
                series.LabelForeColor = Color.Black;
                series.ToolTip = "#VALX: #VALY руб.";

                DataTable sortedData = new DataTable();
                sortedData.Columns.Add("ФИО");
                sortedData.Columns.Add("Оклад", typeof(decimal));

                for (int i = 0; i < отдел_кадровBindingSource.Count; i++)
                {
                    DataRowView row = (DataRowView)отдел_кадровBindingSource[i];
                    sortedData.Rows.Add(row["ФИО"].ToString(), Convert.ToDecimal(row["Оклад"]));
                }

                DataRow[] sortedRows = sortedData.Select("", "Оклад DESC");

                foreach (DataRow row in sortedRows)
                {
                    string fio = row["ФИО"].ToString();
                    decimal salary = Convert.ToDecimal(row["Оклад"]);

                    if (fio.Length > 15)
                        fio = fio.Substring(0, 12) + "...";

                    series.Points.AddXY(fio, salary);
                }

                chart1.Series.Add(series);

                this.Text = "Гистограмма заработной платы";
                lblTitle.Text = $"Гистограмма окладов сотрудников (всего: {отдел_кадровBindingSource.Count})";
                lblTitle.Font = new Font("Times New Roman", 14, FontStyle.Bold);
                lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных для гистограммы: " + ex.Message, "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblTitle_Click(object sender, EventArgs e) { }
        private void chart1_Click(object sender, EventArgs e) { }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void HRChartForm_Load_1(object sender, EventArgs e)
        {
            // Не используется
        }
    }
}