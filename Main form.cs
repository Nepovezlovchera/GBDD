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
    public partial class Main_form : Form
    {
        public Main_form()
        {
            InitializeComponent();

            tabControlMain.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControlMain.SizeMode = TabSizeMode.Fixed;
            tabControlMain.ItemSize = new Size(140, 35);
            tabControlMain.DrawItem += tabControl1_DrawItem;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Main_form_Load(object sender, EventArgs e)
        {

        }
        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tabControl = sender as TabControl;
            TabPage tabPage = tabControl.TabPages[e.Index];

            bool selected = e.Index == tabControl.SelectedIndex;

            Color backColor = selected
                ? Color.FromArgb(45, 91, 134)
                : Color.FromArgb(230, 236, 245);

            Color textColor = selected ? Color.White : Color.Black;

            using (SolidBrush brush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            TextRenderer.DrawText(
                e.Graphics,
                tabPage.Text,
                tabControl.Font,
                e.Bounds,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EmployeesForm employeesForm = new EmployeesForm();
            employeesForm.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            FiltersForm filtersForm = new FiltersForm();
            filtersForm.Show();
        }

        private void buttonPositions_Click(object sender, EventArgs e)
        {
            PositionsForm positionsForm = new PositionsForm();
            positionsForm.Show();
        }

        private void buttonRanks_Click(object sender, EventArgs e)
        {
            RanksForm ranksForm = new RanksForm();
            ranksForm.Show();
        }

        private void buttonStaffQuery_Click(object sender, EventArgs e)
        {
            HRTableViewForm hRTableViewForm = new HRTableViewForm();
            hRTableViewForm.Show();
        }

        private void buttonDrivers_Click(object sender, EventArgs e)
        {
            DriversForm driversForm = new DriversForm();
            driversForm.Show();
        }

        private void buttonCars_Click(object sender, EventArgs e)
        {
            CarsForm carsForm = new CarsForm();
            carsForm.Show();
        }

        private void buttonBrands_Click(object sender, EventArgs e)
        {
            BrandsForm brandsForm = new BrandsForm();
            brandsForm.Show();
        }

        private void buttonCarsList_Click(object sender, EventArgs e)
        {
            CarsListViewForm carsListViewForm  = new CarsListViewForm();
            carsListViewForm.Show();
        }

        private void buttonStolenCars_Click(object sender, EventArgs e)
        {
            StolenCarsForm stolenCarsForm = new StolenCarsForm();
            stolenCarsForm.Show();
        }

        private void buttonStolenList_Click(object sender, EventArgs e)
        {
            StolenListViewForm stolenListViewForm = new StolenListViewForm();
            stolenListViewForm.Show();
        }

        private void buttonAbout_Click(object sender, EventArgs e)
        {
            AboutForm aboutForm = new AboutForm();
            aboutForm.ShowDialog();
        }

        private void buttonChart_Click(object sender, EventArgs e)
        {
            HRChartForm hRChartForm = new HRChartForm();
            hRChartForm.Show();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            // Подтверждение выхода из программы
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите выйти из программы?",
                "Выход",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit(); // Закрывает всё приложение
            }
        }

        private void buttonReportEmployees_Click(object sender, EventArgs e)
        {
            EmployeesReportForm reportForm = new EmployeesReportForm();
            reportForm.ShowDialog();
        }

        private void buttonReportPositions_Click(object sender, EventArgs e)
        {
            PositionsReportForm positionsReportForm = new PositionsReportForm();
            positionsReportForm.ShowDialog();
        }

        private void buttonReportRanks_Click(object sender, EventArgs e)
        {
            RanksReportForm ranksReportForm = new RanksReportForm();
            ranksReportForm.ShowDialog();
        }

        private void buttonReportStaff_Click(object sender, EventArgs e)
        {
            HRReportForm hRReportForm = new HRReportForm();
            hRReportForm.ShowDialog();
        }

        private void buttonReportDrivers_Click(object sender, EventArgs e)
        {
            DriversReportForm driversReportForm = new DriversReportForm();
            driversReportForm.ShowDialog();
        }

        private void buttonReportCars_Click(object sender, EventArgs e)
        {
            CarsReportForm carsReportForm = new CarsReportForm();
            carsReportForm.ShowDialog();
        }

        private void buttonReportBrands_Click(object sender, EventArgs e)
        {
            BrandsReportForm brandsReportForm = new BrandsReportForm();
            brandsReportForm.ShowDialog();
        }

        private void buttonReportCarList_Click(object sender, EventArgs e)
        {
            CarsListReportForm carsListReportForm = new CarsListReportForm();
            carsListReportForm.ShowDialog();
        }

        private void buttonReportStolenCars_Click(object sender, EventArgs e)
        {
            StolenCarsReportForm stolenCarsReportForm = new StolenCarsReportForm();
            stolenCarsReportForm.ShowDialog();
        }

        private void buttonReportStolenList_Click(object sender, EventArgs e)
        {
            StolenListReportForm stolenListReportForm = new StolenListReportForm();
            stolenListReportForm.ShowDialog();
        }
    }
}
