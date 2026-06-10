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
    public partial class FiltersForm : Form
    {
        public FiltersForm()
        {
            InitializeComponent();

            // Стилизация TabControl (точно как в Main_form)
            tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.ItemSize = new Size(140, 35);
            tabControl1.DrawItem += tabControl1_DrawItem;
        }

        // ==================== СТИЛЬ ВКЛАДОК (TabControl) ====================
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

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void buttonStolenList_Click(object sender, EventArgs e)
        {

        }

        private void buttonCarsList_Click(object sender, EventArgs e)
        {

        }

        private void buttonStaffQuery_Click(object sender, EventArgs e)
        {

        }

        private void buttonStolenCars_Click(object sender, EventArgs e)
        {

        }

        private void buttonCars_Click(object sender, EventArgs e)
        {

        }

        private void buttonDrivers_Click(object sender, EventArgs e)
        {

        }

        private void buttonBrands_Click(object sender, EventArgs e)
        {

        }

        private void buttonRanks_Click(object sender, EventArgs e)
        {

        }

        private void buttonPositions_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            EmployeesFilterLieutenantsForm employeesFilterLieutenantsForm = new EmployeesFilterLieutenantsForm();
            employeesFilterLieutenantsForm.ShowDialog();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button21_Click(object sender, EventArgs e)
        {
            EmployeesFilterLieutenantsReportForm employeesFilterLieutenantsReportForm = new EmployeesFilterLieutenantsReportForm();
            employeesFilterLieutenantsReportForm.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            HeadOfDepartmentForm headOfDepartmentForm = new HeadOfDepartmentForm();
            headOfDepartmentForm.ShowDialog();
        }

        private void button31_Click(object sender, EventArgs e)
        {
            SeniorLieutenantReportForm seniorLieutenantReportForm = new SeniorLieutenantReportForm();
            seniorLieutenantReportForm.ShowDialog();
        }

        private void button30_Click(object sender, EventArgs e)
        {
            SeniorLieutenant seniorLieutenant = new SeniorLieutenant();
            seniorLieutenant.ShowDialog();
        }

        private void button22_Click(object sender, EventArgs e)
        {
            CaptainsReportForm captainsReportForm = new CaptainsReportForm();
            captainsReportForm.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            CaptainsForm captainsForm = new CaptainsForm();
            captainsForm.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            MajorsForm majorsForm = new MajorsForm();
            majorsForm.ShowDialog();
        }

        private void button20_Click(object sender, EventArgs e)
        {
            MajorsReportForm majorsReportForm = new MajorsReportForm();
            majorsReportForm.ShowDialog();
        }

        private void buttonEmployees_Click(object sender, EventArgs e)
        {
            LieutenantColonelsForm lieutenantColonelsForm = new LieutenantColonelsForm();
            lieutenantColonelsForm.ShowDialog();
        }

        private void button29_Click(object sender, EventArgs e)
        {
            LieutenantColonelsReportForm lieutenantColonelsReportForm = new LieutenantColonelsReportForm();
            lieutenantColonelsReportForm.ShowDialog();
        }

        private void button24_Click(object sender, EventArgs e)
        {
            InspectorsReportForm inspectorsReportForm = new InspectorsReportForm();
            inspectorsReportForm.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            InspectorsForm inspectorsForm = new InspectorsForm();
            inspectorsForm.ShowDialog();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            SeniorInspectorReportForm seniorInspectorReportForm = new SeniorInspectorReportForm();
            seniorInspectorReportForm.ShowDialog();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            SeniorInspectorForm seniorInspectorForm = new SeniorInspectorForm();
            seniorInspectorForm.ShowDialog();
        }

        private void button25_Click(object sender, EventArgs e)
        {
            InvestigatorReportForm investigatorReportForm = new InvestigatorReportForm();
            investigatorReportForm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            InvestigatorForm investigatorForm = new InvestigatorForm();
            investigatorForm.ShowDialog();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            RegistrarsForm registrarsForm = new RegistrarsForm();
            registrarsForm.ShowDialog();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            RegistrarsReportForm registrarsReportForm = new RegistrarsReportForm();
            registrarsReportForm.ShowDialog();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            HeadOfDepartmentReportForm headOfDepartmentReportForm = new HeadOfDepartmentReportForm();
            headOfDepartmentReportForm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CarsOwnerShevtsovForm carsOwnerShevtsovForm = new CarsOwnerShevtsovForm();
            carsOwnerShevtsovForm.ShowDialog();
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            CarsOwnerAndreevForm carsOwnerAndreevForm = new CarsOwnerAndreevForm();
            carsOwnerAndreevForm.ShowDialog();
        }

        private void button28_Click(object sender, EventArgs e)
        {
            CarsOwnerAndreevReportForm carsOwnerAndreevReportForm  = new CarsOwnerAndreevReportForm();
            carsOwnerAndreevReportForm.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            CarsTOPpassedForm carsTOPpassedForm = new CarsTOPpassedForm();
            carsTOPpassedForm.ShowDialog();
        }

        private void button23_Click(object sender, EventArgs e)
        {
            CarsTOPpassedReportForm carsTOPpassedReportForm = new CarsTOPpassedReportForm();
            carsTOPpassedReportForm.ShowDialog();
        }

        private void button26_Click(object sender, EventArgs e)
        {
            CarsTONotPassedReportForm carsTONotPassedReportForm = new CarsTONotPassedReportForm();
            carsTONotPassedReportForm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CarsTONotPassedForm carsTONotPassedForm=new CarsTONotPassedForm();
            carsTONotPassedForm.ShowDialog();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            StolenFoundForm stolenFoundForm = new StolenFoundForm();
            stolenFoundForm.ShowDialog();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            StolenFoundReportForm stolenFoundReportForm = new StolenFoundReportForm();
            stolenFoundReportForm.ShowDialog();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            StolenNotFoundForm stolenNotFoundForm = new StolenNotFoundForm();
            stolenNotFoundForm.ShowDialog();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            StolenNotFoundReportForm stolenNotFoundReportForm = new StolenNotFoundReportForm();
            stolenNotFoundReportForm.ShowDialog();
        }
    }
}
