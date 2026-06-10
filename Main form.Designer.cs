namespace GBDD
{
    partial class Main_form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.buttonFilters = new System.Windows.Forms.Button();
            this.buttonStolenList = new System.Windows.Forms.Button();
            this.buttonCarsList = new System.Windows.Forms.Button();
            this.buttonStaffQuery = new System.Windows.Forms.Button();
            this.buttonStolenCars = new System.Windows.Forms.Button();
            this.buttonCars = new System.Windows.Forms.Button();
            this.buttonDrivers = new System.Windows.Forms.Button();
            this.buttonBrands = new System.Windows.Forms.Button();
            this.buttonRanks = new System.Windows.Forms.Button();
            this.buttonPositions = new System.Windows.Forms.Button();
            this.buttonEmployees = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.buttonReportRanks = new System.Windows.Forms.Button();
            this.buttonReportStolenList = new System.Windows.Forms.Button();
            this.buttonReportCarList = new System.Windows.Forms.Button();
            this.buttonReportStaff = new System.Windows.Forms.Button();
            this.buttonReportStolenCars = new System.Windows.Forms.Button();
            this.buttonReportCars = new System.Windows.Forms.Button();
            this.buttonReportDrivers = new System.Windows.Forms.Button();
            this.buttonReportBrands = new System.Windows.Forms.Button();
            this.buttonReportPositions = new System.Windows.Forms.Button();
            this.buttonReportEmployees = new System.Windows.Forms.Button();
            this.buttonAbout = new System.Windows.Forms.Button();
            this.buttonChart = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.tabControlMain.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label1.Location = new System.Drawing.Point(354, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 29);
            this.label1.TabIndex = 0;
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label2.Location = new System.Drawing.Point(29, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 24);
            this.label2.TabIndex = 1;
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.ForeColor = System.Drawing.Color.Navy;
            this.label3.Location = new System.Drawing.Point(0, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(131, 37);
            this.label3.TabIndex = 2;
            this.label3.Text = "ГИБДД";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabPage1);
            this.tabControlMain.Controls.Add(this.tabPage2);
            this.tabControlMain.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tabControlMain.ItemSize = new System.Drawing.Size(140, 35);
            this.tabControlMain.Location = new System.Drawing.Point(40, 100);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(900, 430);
            this.tabControlMain.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControlMain.TabIndex = 3;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.buttonFilters);
            this.tabPage1.Controls.Add(this.buttonStolenList);
            this.tabPage1.Controls.Add(this.buttonCarsList);
            this.tabPage1.Controls.Add(this.buttonStaffQuery);
            this.tabPage1.Controls.Add(this.buttonStolenCars);
            this.tabPage1.Controls.Add(this.buttonCars);
            this.tabPage1.Controls.Add(this.buttonDrivers);
            this.tabPage1.Controls.Add(this.buttonBrands);
            this.tabPage1.Controls.Add(this.buttonRanks);
            this.tabPage1.Controls.Add(this.buttonPositions);
            this.tabPage1.Controls.Add(this.buttonEmployees);
            this.tabPage1.Location = new System.Drawing.Point(4, 39);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(892, 387);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Формы";
            // 
            // buttonFilters
            // 
            this.buttonFilters.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonFilters.ForeColor = System.Drawing.Color.White;
            this.buttonFilters.Location = new System.Drawing.Point(616, 16);
            this.buttonFilters.Name = "buttonFilters";
            this.buttonFilters.Size = new System.Drawing.Size(180, 61);
            this.buttonFilters.TabIndex = 10;
            this.buttonFilters.Text = "Фильтры";
            this.buttonFilters.UseVisualStyleBackColor = false;
            this.buttonFilters.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // buttonStolenList
            // 
            this.buttonStolenList.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonStolenList.ForeColor = System.Drawing.Color.White;
            this.buttonStolenList.Location = new System.Drawing.Point(346, 284);
            this.buttonStolenList.Name = "buttonStolenList";
            this.buttonStolenList.Size = new System.Drawing.Size(180, 61);
            this.buttonStolenList.TabIndex = 9;
            this.buttonStolenList.Text = "Список угонов";
            this.buttonStolenList.UseVisualStyleBackColor = false;
            this.buttonStolenList.Click += new System.EventHandler(this.buttonStolenList_Click);
            // 
            // buttonCarsList
            // 
            this.buttonCarsList.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonCarsList.ForeColor = System.Drawing.Color.White;
            this.buttonCarsList.Location = new System.Drawing.Point(346, 150);
            this.buttonCarsList.Name = "buttonCarsList";
            this.buttonCarsList.Size = new System.Drawing.Size(180, 61);
            this.buttonCarsList.TabIndex = 8;
            this.buttonCarsList.Text = "Список автомобилей";
            this.buttonCarsList.UseVisualStyleBackColor = false;
            this.buttonCarsList.Click += new System.EventHandler(this.buttonCarsList_Click);
            // 
            // buttonStaffQuery
            // 
            this.buttonStaffQuery.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonStaffQuery.ForeColor = System.Drawing.Color.White;
            this.buttonStaffQuery.Location = new System.Drawing.Point(76, 217);
            this.buttonStaffQuery.Name = "buttonStaffQuery";
            this.buttonStaffQuery.Size = new System.Drawing.Size(180, 61);
            this.buttonStaffQuery.TabIndex = 7;
            this.buttonStaffQuery.Text = "Отдел кадров";
            this.buttonStaffQuery.UseVisualStyleBackColor = false;
            this.buttonStaffQuery.Click += new System.EventHandler(this.buttonStaffQuery_Click);
            // 
            // buttonStolenCars
            // 
            this.buttonStolenCars.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonStolenCars.ForeColor = System.Drawing.Color.White;
            this.buttonStolenCars.Location = new System.Drawing.Point(346, 217);
            this.buttonStolenCars.Name = "buttonStolenCars";
            this.buttonStolenCars.Size = new System.Drawing.Size(180, 61);
            this.buttonStolenCars.TabIndex = 6;
            this.buttonStolenCars.Text = "Автомобили в угоне";
            this.buttonStolenCars.UseVisualStyleBackColor = false;
            this.buttonStolenCars.Click += new System.EventHandler(this.buttonStolenCars_Click);
            // 
            // buttonCars
            // 
            this.buttonCars.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonCars.ForeColor = System.Drawing.Color.White;
            this.buttonCars.Location = new System.Drawing.Point(346, 16);
            this.buttonCars.Name = "buttonCars";
            this.buttonCars.Size = new System.Drawing.Size(180, 61);
            this.buttonCars.TabIndex = 5;
            this.buttonCars.Text = "Автомобили";
            this.buttonCars.UseVisualStyleBackColor = false;
            this.buttonCars.Click += new System.EventHandler(this.buttonCars_Click);
            // 
            // buttonDrivers
            // 
            this.buttonDrivers.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonDrivers.ForeColor = System.Drawing.Color.White;
            this.buttonDrivers.Location = new System.Drawing.Point(76, 284);
            this.buttonDrivers.Name = "buttonDrivers";
            this.buttonDrivers.Size = new System.Drawing.Size(180, 61);
            this.buttonDrivers.TabIndex = 4;
            this.buttonDrivers.Text = "Водители";
            this.buttonDrivers.UseVisualStyleBackColor = false;
            this.buttonDrivers.Click += new System.EventHandler(this.buttonDrivers_Click);
            // 
            // buttonBrands
            // 
            this.buttonBrands.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonBrands.ForeColor = System.Drawing.Color.White;
            this.buttonBrands.Location = new System.Drawing.Point(346, 83);
            this.buttonBrands.Name = "buttonBrands";
            this.buttonBrands.Size = new System.Drawing.Size(180, 61);
            this.buttonBrands.TabIndex = 3;
            this.buttonBrands.Text = "Марки автомобилей";
            this.buttonBrands.UseVisualStyleBackColor = false;
            this.buttonBrands.Click += new System.EventHandler(this.buttonBrands_Click);
            // 
            // buttonRanks
            // 
            this.buttonRanks.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonRanks.ForeColor = System.Drawing.Color.White;
            this.buttonRanks.Location = new System.Drawing.Point(76, 150);
            this.buttonRanks.Name = "buttonRanks";
            this.buttonRanks.Size = new System.Drawing.Size(180, 61);
            this.buttonRanks.TabIndex = 2;
            this.buttonRanks.Text = "Звания";
            this.buttonRanks.UseVisualStyleBackColor = false;
            this.buttonRanks.Click += new System.EventHandler(this.buttonRanks_Click);
            // 
            // buttonPositions
            // 
            this.buttonPositions.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonPositions.ForeColor = System.Drawing.Color.White;
            this.buttonPositions.Location = new System.Drawing.Point(76, 83);
            this.buttonPositions.Name = "buttonPositions";
            this.buttonPositions.Size = new System.Drawing.Size(180, 61);
            this.buttonPositions.TabIndex = 1;
            this.buttonPositions.Text = "Должности";
            this.buttonPositions.UseVisualStyleBackColor = false;
            this.buttonPositions.Click += new System.EventHandler(this.buttonPositions_Click);
            // 
            // buttonEmployees
            // 
            this.buttonEmployees.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonEmployees.ForeColor = System.Drawing.Color.White;
            this.buttonEmployees.Location = new System.Drawing.Point(76, 16);
            this.buttonEmployees.Name = "buttonEmployees";
            this.buttonEmployees.Size = new System.Drawing.Size(180, 61);
            this.buttonEmployees.TabIndex = 0;
            this.buttonEmployees.Text = "Сотрудники";
            this.buttonEmployees.UseVisualStyleBackColor = false;
            this.buttonEmployees.Click += new System.EventHandler(this.button1_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.White;
            this.tabPage2.Controls.Add(this.buttonReportRanks);
            this.tabPage2.Controls.Add(this.buttonReportStolenList);
            this.tabPage2.Controls.Add(this.buttonReportCarList);
            this.tabPage2.Controls.Add(this.buttonReportStaff);
            this.tabPage2.Controls.Add(this.buttonReportStolenCars);
            this.tabPage2.Controls.Add(this.buttonReportCars);
            this.tabPage2.Controls.Add(this.buttonReportDrivers);
            this.tabPage2.Controls.Add(this.buttonReportBrands);
            this.tabPage2.Controls.Add(this.buttonReportPositions);
            this.tabPage2.Controls.Add(this.buttonReportEmployees);
            this.tabPage2.Location = new System.Drawing.Point(4, 39);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(892, 387);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Отчёты";
            // 
            // buttonReportRanks
            // 
            this.buttonReportRanks.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonReportRanks.ForeColor = System.Drawing.Color.White;
            this.buttonReportRanks.Location = new System.Drawing.Point(76, 140);
            this.buttonReportRanks.Name = "buttonReportRanks";
            this.buttonReportRanks.Size = new System.Drawing.Size(180, 61);
            this.buttonReportRanks.TabIndex = 10;
            this.buttonReportRanks.Text = "Отчёт Звания";
            this.buttonReportRanks.UseVisualStyleBackColor = false;
            this.buttonReportRanks.Click += new System.EventHandler(this.buttonReportRanks_Click);
            // 
            // buttonReportStolenList
            // 
            this.buttonReportStolenList.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonReportStolenList.ForeColor = System.Drawing.Color.White;
            this.buttonReportStolenList.Location = new System.Drawing.Point(346, 274);
            this.buttonReportStolenList.Name = "buttonReportStolenList";
            this.buttonReportStolenList.Size = new System.Drawing.Size(180, 61);
            this.buttonReportStolenList.TabIndex = 9;
            this.buttonReportStolenList.Text = "Отчёт Список угонов";
            this.buttonReportStolenList.UseVisualStyleBackColor = false;
            this.buttonReportStolenList.Click += new System.EventHandler(this.buttonReportStolenList_Click);
            // 
            // buttonReportCarList
            // 
            this.buttonReportCarList.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonReportCarList.ForeColor = System.Drawing.Color.White;
            this.buttonReportCarList.Location = new System.Drawing.Point(346, 140);
            this.buttonReportCarList.Name = "buttonReportCarList";
            this.buttonReportCarList.Size = new System.Drawing.Size(180, 61);
            this.buttonReportCarList.TabIndex = 8;
            this.buttonReportCarList.Text = "Отчёт Список автомобилей";
            this.buttonReportCarList.UseVisualStyleBackColor = false;
            this.buttonReportCarList.Click += new System.EventHandler(this.buttonReportCarList_Click);
            // 
            // buttonReportStaff
            // 
            this.buttonReportStaff.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonReportStaff.ForeColor = System.Drawing.Color.White;
            this.buttonReportStaff.Location = new System.Drawing.Point(76, 207);
            this.buttonReportStaff.Name = "buttonReportStaff";
            this.buttonReportStaff.Size = new System.Drawing.Size(180, 61);
            this.buttonReportStaff.TabIndex = 7;
            this.buttonReportStaff.Text = "Отчёт Отдел кадров";
            this.buttonReportStaff.UseVisualStyleBackColor = false;
            this.buttonReportStaff.Click += new System.EventHandler(this.buttonReportStaff_Click);
            // 
            // buttonReportStolenCars
            // 
            this.buttonReportStolenCars.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonReportStolenCars.ForeColor = System.Drawing.Color.White;
            this.buttonReportStolenCars.Location = new System.Drawing.Point(346, 207);
            this.buttonReportStolenCars.Name = "buttonReportStolenCars";
            this.buttonReportStolenCars.Size = new System.Drawing.Size(180, 61);
            this.buttonReportStolenCars.TabIndex = 6;
            this.buttonReportStolenCars.Text = "Отчёт Автомобили в угоне";
            this.buttonReportStolenCars.UseVisualStyleBackColor = false;
            this.buttonReportStolenCars.Click += new System.EventHandler(this.buttonReportStolenCars_Click);
            // 
            // buttonReportCars
            // 
            this.buttonReportCars.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonReportCars.ForeColor = System.Drawing.Color.White;
            this.buttonReportCars.Location = new System.Drawing.Point(346, 6);
            this.buttonReportCars.Name = "buttonReportCars";
            this.buttonReportCars.Size = new System.Drawing.Size(180, 61);
            this.buttonReportCars.TabIndex = 5;
            this.buttonReportCars.Text = "Отчёт Автомобили";
            this.buttonReportCars.UseVisualStyleBackColor = false;
            this.buttonReportCars.Click += new System.EventHandler(this.buttonReportCars_Click);
            // 
            // buttonReportDrivers
            // 
            this.buttonReportDrivers.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonReportDrivers.ForeColor = System.Drawing.Color.White;
            this.buttonReportDrivers.Location = new System.Drawing.Point(76, 274);
            this.buttonReportDrivers.Name = "buttonReportDrivers";
            this.buttonReportDrivers.Size = new System.Drawing.Size(180, 61);
            this.buttonReportDrivers.TabIndex = 4;
            this.buttonReportDrivers.Text = "Отчёт Водители";
            this.buttonReportDrivers.UseVisualStyleBackColor = false;
            this.buttonReportDrivers.Click += new System.EventHandler(this.buttonReportDrivers_Click);
            // 
            // buttonReportBrands
            // 
            this.buttonReportBrands.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonReportBrands.ForeColor = System.Drawing.Color.White;
            this.buttonReportBrands.Location = new System.Drawing.Point(346, 73);
            this.buttonReportBrands.Name = "buttonReportBrands";
            this.buttonReportBrands.Size = new System.Drawing.Size(180, 61);
            this.buttonReportBrands.TabIndex = 3;
            this.buttonReportBrands.Text = "Отчёт Марки автомобилей";
            this.buttonReportBrands.UseVisualStyleBackColor = false;
            this.buttonReportBrands.Click += new System.EventHandler(this.buttonReportBrands_Click);
            // 
            // buttonReportPositions
            // 
            this.buttonReportPositions.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonReportPositions.ForeColor = System.Drawing.Color.White;
            this.buttonReportPositions.Location = new System.Drawing.Point(76, 73);
            this.buttonReportPositions.Name = "buttonReportPositions";
            this.buttonReportPositions.Size = new System.Drawing.Size(180, 61);
            this.buttonReportPositions.TabIndex = 2;
            this.buttonReportPositions.Text = "Отчёт Должности";
            this.buttonReportPositions.UseVisualStyleBackColor = false;
            this.buttonReportPositions.Click += new System.EventHandler(this.buttonReportPositions_Click);
            // 
            // buttonReportEmployees
            // 
            this.buttonReportEmployees.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonReportEmployees.ForeColor = System.Drawing.Color.White;
            this.buttonReportEmployees.Location = new System.Drawing.Point(76, 6);
            this.buttonReportEmployees.Name = "buttonReportEmployees";
            this.buttonReportEmployees.Size = new System.Drawing.Size(180, 61);
            this.buttonReportEmployees.TabIndex = 1;
            this.buttonReportEmployees.Text = "Отчёт Сотрудники";
            this.buttonReportEmployees.UseVisualStyleBackColor = false;
            this.buttonReportEmployees.Click += new System.EventHandler(this.buttonReportEmployees_Click);
            // 
            // buttonAbout
            // 
            this.buttonAbout.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonAbout.ForeColor = System.Drawing.Color.White;
            this.buttonAbout.Location = new System.Drawing.Point(120, 536);
            this.buttonAbout.Name = "buttonAbout";
            this.buttonAbout.Size = new System.Drawing.Size(180, 61);
            this.buttonAbout.TabIndex = 4;
            this.buttonAbout.Text = "О программе";
            this.buttonAbout.UseVisualStyleBackColor = false;
            this.buttonAbout.Click += new System.EventHandler(this.buttonAbout_Click);
            // 
            // buttonChart
            // 
            this.buttonChart.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonChart.ForeColor = System.Drawing.Color.White;
            this.buttonChart.Location = new System.Drawing.Point(390, 536);
            this.buttonChart.Name = "buttonChart";
            this.buttonChart.Size = new System.Drawing.Size(180, 61);
            this.buttonChart.TabIndex = 5;
            this.buttonChart.Text = "Гистограмма окладов";
            this.buttonChart.UseVisualStyleBackColor = false;
            this.buttonChart.Click += new System.EventHandler(this.buttonChart_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.RoyalBlue;
            this.buttonExit.ForeColor = System.Drawing.Color.White;
            this.buttonExit.Location = new System.Drawing.Point(660, 536);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(180, 61);
            this.buttonExit.TabIndex = 6;
            this.buttonExit.Text = "Выход";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // Main_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(982, 702);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.buttonChart);
            this.Controls.Add(this.buttonAbout);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Main_form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Главная кнопочная форма";
            this.Load += new System.EventHandler(this.Main_form_Load);
            this.tabControlMain.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button buttonStolenList;
        private System.Windows.Forms.Button buttonCarsList;
        private System.Windows.Forms.Button buttonStaffQuery;
        private System.Windows.Forms.Button buttonStolenCars;
        private System.Windows.Forms.Button buttonCars;
        private System.Windows.Forms.Button buttonDrivers;
        private System.Windows.Forms.Button buttonBrands;
        private System.Windows.Forms.Button buttonRanks;
        private System.Windows.Forms.Button buttonPositions;
        private System.Windows.Forms.Button buttonEmployees;
        private System.Windows.Forms.Button buttonAbout;
        private System.Windows.Forms.Button buttonChart;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.Button buttonFilters;
        private System.Windows.Forms.Button buttonReportRanks;
        private System.Windows.Forms.Button buttonReportStolenList;
        private System.Windows.Forms.Button buttonReportCarList;
        private System.Windows.Forms.Button buttonReportStaff;
        private System.Windows.Forms.Button buttonReportStolenCars;
        private System.Windows.Forms.Button buttonReportCars;
        private System.Windows.Forms.Button buttonReportDrivers;
        private System.Windows.Forms.Button buttonReportBrands;
        private System.Windows.Forms.Button buttonReportPositions;
        private System.Windows.Forms.Button buttonReportEmployees;
    }
}