namespace GBDD
{
    partial class CarsOwnerShevtsovReportForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CarsOwnerShevtsovReportForm));
            this.gIBDD_variant_22DataSet1 = new GBDD.GIBDD_variant_22DataSet1();
            this.фильтр_автомобили_владельца_ШевцовBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.фильтр_автомобили_владельца_ШевцовTableAdapter = new GBDD.GIBDD_variant_22DataSet1TableAdapters.Фильтр_автомобили_владельца_ШевцовTableAdapter();
            this.tableAdapterManager = new GBDD.GIBDD_variant_22DataSet1TableAdapters.TableAdapterManager();
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.фильтр_автомобили_владельца_ШевцовBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.фильтр_автомобили_владельца_ШевцовDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gIBDD_variant_22DataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.фильтр_автомобили_владельца_ШевцовBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.фильтр_автомобили_владельца_ШевцовBindingNavigator)).BeginInit();
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.фильтр_автомобили_владельца_ШевцовDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // gIBDD_variant_22DataSet1
            // 
            this.gIBDD_variant_22DataSet1.DataSetName = "GIBDD_variant_22DataSet1";
            this.gIBDD_variant_22DataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // фильтр_автомобили_владельца_ШевцовBindingSource
            // 
            this.фильтр_автомобили_владельца_ШевцовBindingSource.DataMember = "Фильтр_автомобили_владельца_Шевцов";
            this.фильтр_автомобили_владельца_ШевцовBindingSource.DataSource = this.gIBDD_variant_22DataSet1;
            // 
            // фильтр_автомобили_владельца_ШевцовTableAdapter
            // 
            this.фильтр_автомобили_владельца_ШевцовTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Connection = null;
            this.tableAdapterManager.UpdateOrder = GBDD.GIBDD_variant_22DataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.Автомобили_в_угонеTableAdapter = null;
            this.tableAdapterManager.АвтомобилиTableAdapter = null;
            this.tableAdapterManager.ВодителиTableAdapter = null;
            this.tableAdapterManager.ДолжностиTableAdapter = null;
            this.tableAdapterManager.ЗванияTableAdapter = null;
            this.tableAdapterManager.Марки_автомобилейTableAdapter = null;
            this.tableAdapterManager.СотрудникиTableAdapter = null;
            // 
            // фильтр_автомобили_владельца_ШевцовBindingNavigator
            // 
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.BindingSource = this.фильтр_автомобили_владельца_ШевцовBindingSource;
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.фильтр_автомобили_владельца_ШевцовBindingNavigatorSaveItem});
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.Name = "фильтр_автомобили_владельца_ШевцовBindingNavigator";
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.Size = new System.Drawing.Size(1924, 31);
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.TabIndex = 0;
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.Text = "bindingNavigator1";
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.RefreshItems += new System.EventHandler(this.фильтр_автомобили_владельца_ШевцовBindingNavigator_RefreshItems);
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(29, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Переместить в начало";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(29, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Переместить назад";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Положение";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 27);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Текущее положение";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(55, 20);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 6);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMoveNextItem.Text = "Переместить вперед";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMoveLastItem.Text = "Переместить в конец";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 6);
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(29, 28);
            this.bindingNavigatorAddNewItem.Text = "Добавить";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorDeleteItem.Text = "Удалить";
            // 
            // фильтр_автомобили_владельца_ШевцовBindingNavigatorSaveItem
            // 
            this.фильтр_автомобили_владельца_ШевцовBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.фильтр_автомобили_владельца_ШевцовBindingNavigatorSaveItem.Enabled = false;
            this.фильтр_автомобили_владельца_ШевцовBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("фильтр_автомобили_владельца_ШевцовBindingNavigatorSaveItem.Image")));
            this.фильтр_автомобили_владельца_ШевцовBindingNavigatorSaveItem.Name = "фильтр_автомобили_владельца_ШевцовBindingNavigatorSaveItem";
            this.фильтр_автомобили_владельца_ШевцовBindingNavigatorSaveItem.Size = new System.Drawing.Size(29, 24);
            this.фильтр_автомобили_владельца_ШевцовBindingNavigatorSaveItem.Text = "Сохранить данные";
            // 
            // фильтр_автомобили_владельца_ШевцовDataGridView
            // 
            this.фильтр_автомобили_владельца_ШевцовDataGridView.AutoGenerateColumns = false;
            this.фильтр_автомобили_владельца_ШевцовDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.фильтр_автомобили_владельца_ШевцовDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.фильтр_автомобили_владельца_ШевцовDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewCheckBoxColumn1,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn12,
            this.dataGridViewTextBoxColumn13,
            this.dataGridViewTextBoxColumn14,
            this.dataGridViewTextBoxColumn15,
            this.dataGridViewTextBoxColumn16});
            this.фильтр_автомобили_владельца_ШевцовDataGridView.DataSource = this.фильтр_автомобили_владельца_ШевцовBindingSource;
            this.фильтр_автомобили_владельца_ШевцовDataGridView.Location = new System.Drawing.Point(0, 80);
            this.фильтр_автомобили_владельца_ШевцовDataGridView.Name = "фильтр_автомобили_владельца_ШевцовDataGridView";
            this.фильтр_автомобили_владельца_ШевцовDataGridView.RowHeadersWidth = 51;
            this.фильтр_автомобили_владельца_ШевцовDataGridView.RowTemplate.Height = 24;
            this.фильтр_автомобили_владельца_ШевцовDataGridView.Size = new System.Drawing.Size(2221, 220);
            this.фильтр_автомобили_владельца_ШевцовDataGridView.TabIndex = 1;
            this.фильтр_автомобили_владельца_ШевцовDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.фильтр_автомобили_владельца_ШевцовDataGridView_CellContentClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Регистрационный номер";
            this.dataGridViewTextBoxColumn1.HeaderText = "Регистрационный номер";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Номер кузова";
            this.dataGridViewTextBoxColumn2.HeaderText = "Номер кузова";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Номер двигателя";
            this.dataGridViewTextBoxColumn3.HeaderText = "Номер двигателя";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Номер техпаспорта";
            this.dataGridViewTextBoxColumn4.HeaderText = "Номер техпаспорта";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Дата выпуска";
            this.dataGridViewTextBoxColumn5.HeaderText = "Дата выпуска";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Дата регистрации";
            this.dataGridViewTextBoxColumn6.HeaderText = "Дата регистрации";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Цвет";
            this.dataGridViewTextBoxColumn7.HeaderText = "Цвет";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.DataPropertyName = "Технический осмотр";
            this.dataGridViewCheckBoxColumn1.HeaderText = "Технический осмотр";
            this.dataGridViewCheckBoxColumn1.MinimumWidth = 6;
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "Дата технического осмотра";
            this.dataGridViewTextBoxColumn8.HeaderText = "Дата технического осмотра";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "Описание автомобиля";
            this.dataGridViewTextBoxColumn9.HeaderText = "Описание автомобиля";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.DataPropertyName = "Марка";
            this.dataGridViewTextBoxColumn10.HeaderText = "Марка";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.DataPropertyName = "Фирма производитель";
            this.dataGridViewTextBoxColumn11.HeaderText = "Фирма производитель";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.DataPropertyName = "Страна производитель";
            this.dataGridViewTextBoxColumn12.HeaderText = "Страна производитель";
            this.dataGridViewTextBoxColumn12.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            // 
            // dataGridViewTextBoxColumn13
            // 
            this.dataGridViewTextBoxColumn13.DataPropertyName = "Категория";
            this.dataGridViewTextBoxColumn13.HeaderText = "Категория";
            this.dataGridViewTextBoxColumn13.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            // 
            // dataGridViewTextBoxColumn14
            // 
            this.dataGridViewTextBoxColumn14.DataPropertyName = "Владелец";
            this.dataGridViewTextBoxColumn14.HeaderText = "Владелец";
            this.dataGridViewTextBoxColumn14.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            // 
            // dataGridViewTextBoxColumn15
            // 
            this.dataGridViewTextBoxColumn15.DataPropertyName = "Номер водительского удостоверения";
            this.dataGridViewTextBoxColumn15.HeaderText = "Номер водительского удостоверения";
            this.dataGridViewTextBoxColumn15.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            // 
            // dataGridViewTextBoxColumn16
            // 
            this.dataGridViewTextBoxColumn16.DataPropertyName = "Сотрудник регистрации";
            this.dataGridViewTextBoxColumn16.HeaderText = "Сотрудник регистрации";
            this.dataGridViewTextBoxColumn16.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(0, 389);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(1924, 61);
            this.btnClose.TabIndex = 15;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.Location = new System.Drawing.Point(0, 31);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(463, 37);
            this.lblTitle.TabIndex = 14;
            this.lblTitle.Text = "Отчёт: Автомобили Шевцова";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // CarsOwnerShevtsovReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.фильтр_автомобили_владельца_ШевцовDataGridView);
            this.Controls.Add(this.фильтр_автомобили_владельца_ШевцовBindingNavigator);
            this.Name = "CarsOwnerShevtsovReportForm";
            this.Text = "Отчёт автомобили Шевцова";
            this.Load += new System.EventHandler(this.CarsOwnerShevtsovReportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gIBDD_variant_22DataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.фильтр_автомобили_владельца_ШевцовBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.фильтр_автомобили_владельца_ШевцовBindingNavigator)).EndInit();
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.ResumeLayout(false);
            this.фильтр_автомобили_владельца_ШевцовBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.фильтр_автомобили_владельца_ШевцовDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private GIBDD_variant_22DataSet1 gIBDD_variant_22DataSet1;
        private System.Windows.Forms.BindingSource фильтр_автомобили_владельца_ШевцовBindingSource;
        private GIBDD_variant_22DataSet1TableAdapters.Фильтр_автомобили_владельца_ШевцовTableAdapter фильтр_автомобили_владельца_ШевцовTableAdapter;
        private GIBDD_variant_22DataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator фильтр_автомобили_владельца_ШевцовBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton фильтр_автомобили_владельца_ШевцовBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView фильтр_автомобили_владельца_ШевцовDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTitle;
    }
}