namespace лаба_11_18
{
    partial class Filter2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Filter2));
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.списокЦенныхБумагToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.списокКомпанийКлиентовToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.инвестированиеDataSet = new лаба_11_18.ИнвестированиеDataSet();
            this.инвестиция3BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.инвестиция_3TableAdapter = new лаба_11_18.ИнвестированиеDataSetTableAdapters.Инвестиция_3TableAdapter();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.компанияклиент1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.компания_клиент_1TableAdapter = new лаба_11_18.ИнвестированиеDataSetTableAdapters.Компания_клиент_1TableAdapter();
            this.ценнаябумага2BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ценная_бумага_2TableAdapter = new лаба_11_18.ИнвестированиеDataSetTableAdapters.Ценная_бумага_2TableAdapter();
            this.iDинвестицииDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.датаинвестированияDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ценаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.количествоценныхбумагDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ожидаемаядоходностьDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iDклиентаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.iDценнойбумагиDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.инвестированиеDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.инвестиция3BindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.компанияклиент1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ценнаябумага2BindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.textBox2);
            this.groupBox2.Controls.Add(this.textBox1);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.checkBox2);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox2.Location = new System.Drawing.Point(450, 36);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(389, 148);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Поиск по цене";
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(21, 104);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(191, 26);
            this.checkBox2.TabIndex = 1;
            this.checkBox2.Text = "Применить фильтр";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(186, 22);
            this.label2.TabIndex = 0;
            this.label2.Text = "Начальное значение";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dateTimePicker2);
            this.groupBox1.Controls.Add(this.dateTimePicker1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(12, 36);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(415, 148);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Поиск по дате";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(21, 104);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(191, 26);
            this.checkBox1.TabIndex = 1;
            this.checkBox1.Text = "Применить фильтр";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Начало периода";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.списокЦенныхБумагToolStripMenuItem,
            this.списокКомпанийКлиентовToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1071, 33);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // списокЦенныхБумагToolStripMenuItem
            // 
            this.списокЦенныхБумагToolStripMenuItem.Name = "списокЦенныхБумагToolStripMenuItem";
            this.списокЦенныхБумагToolStripMenuItem.Size = new System.Drawing.Size(204, 29);
            this.списокЦенныхБумагToolStripMenuItem.Text = "Список ценных бумаг";
            this.списокЦенныхБумагToolStripMenuItem.Click += new System.EventHandler(this.списокЦенныхБумагToolStripMenuItem_Click);
            // 
            // списокКомпанийКлиентовToolStripMenuItem
            // 
            this.списокКомпанийКлиентовToolStripMenuItem.Name = "списокКомпанийКлиентовToolStripMenuItem";
            this.списокКомпанийКлиентовToolStripMenuItem.Size = new System.Drawing.Size(185, 29);
            this.списокКомпанийКлиентовToolStripMenuItem.Text = "Список инвестиций";
            // 
            // инвестированиеDataSet
            // 
            this.инвестированиеDataSet.DataSetName = "ИнвестированиеDataSet";
            this.инвестированиеDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // инвестиция3BindingSource
            // 
            this.инвестиция3BindingSource.DataMember = "Инвестиция_3";
            this.инвестиция3BindingSource.DataSource = this.инвестированиеDataSet;
            // 
            // инвестиция_3TableAdapter
            // 
            this.инвестиция_3TableAdapter.ClearBeforeFill = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Location = new System.Drawing.Point(12, 202);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1040, 212);
            this.panel1.TabIndex = 7;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.iDинвестицииDataGridViewTextBoxColumn,
            this.датаинвестированияDataGridViewTextBoxColumn,
            this.ценаDataGridViewTextBoxColumn,
            this.количествоценныхбумагDataGridViewTextBoxColumn,
            this.ожидаемаядоходностьDataGridViewTextBoxColumn,
            this.iDклиентаDataGridViewTextBoxColumn,
            this.iDценнойбумагиDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.инвестиция3BindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1040, 212);
            this.dataGridView1.TabIndex = 0;
            // 
            // компанияклиент1BindingSource
            // 
            this.компанияклиент1BindingSource.DataMember = "Компания_клиент_1";
            this.компанияклиент1BindingSource.DataSource = this.инвестированиеDataSet;
            // 
            // компания_клиент_1TableAdapter
            // 
            this.компания_клиент_1TableAdapter.ClearBeforeFill = true;
            // 
            // ценнаябумага2BindingSource
            // 
            this.ценнаябумага2BindingSource.DataMember = "Ценная_бумага_2";
            this.ценнаябумага2BindingSource.DataSource = this.инвестированиеDataSet;
            // 
            // ценная_бумага_2TableAdapter
            // 
            this.ценная_бумага_2TableAdapter.ClearBeforeFill = true;
            // 
            // iDинвестицииDataGridViewTextBoxColumn
            // 
            this.iDинвестицииDataGridViewTextBoxColumn.DataPropertyName = "ID_инвестиции";
            this.iDинвестицииDataGridViewTextBoxColumn.HeaderText = "ID_инвестиции";
            this.iDинвестицииDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iDинвестицииDataGridViewTextBoxColumn.Name = "iDинвестицииDataGridViewTextBoxColumn";
            this.iDинвестицииDataGridViewTextBoxColumn.Visible = false;
            this.iDинвестицииDataGridViewTextBoxColumn.Width = 125;
            // 
            // датаинвестированияDataGridViewTextBoxColumn
            // 
            this.датаинвестированияDataGridViewTextBoxColumn.DataPropertyName = "Дата_инвестирования";
            this.датаинвестированияDataGridViewTextBoxColumn.HeaderText = "Дата_инвестирования";
            this.датаинвестированияDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.датаинвестированияDataGridViewTextBoxColumn.Name = "датаинвестированияDataGridViewTextBoxColumn";
            this.датаинвестированияDataGridViewTextBoxColumn.Width = 125;
            // 
            // ценаDataGridViewTextBoxColumn
            // 
            this.ценаDataGridViewTextBoxColumn.DataPropertyName = "Цена";
            this.ценаDataGridViewTextBoxColumn.HeaderText = "Цена";
            this.ценаDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.ценаDataGridViewTextBoxColumn.Name = "ценаDataGridViewTextBoxColumn";
            this.ценаDataGridViewTextBoxColumn.Width = 110;
            // 
            // количествоценныхбумагDataGridViewTextBoxColumn
            // 
            this.количествоценныхбумагDataGridViewTextBoxColumn.DataPropertyName = "Количество_ценных_бумаг";
            this.количествоценныхбумагDataGridViewTextBoxColumn.HeaderText = "Количество";
            this.количествоценныхбумагDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.количествоценныхбумагDataGridViewTextBoxColumn.Name = "количествоценныхбумагDataGridViewTextBoxColumn";
            // 
            // ожидаемаядоходностьDataGridViewTextBoxColumn
            // 
            this.ожидаемаядоходностьDataGridViewTextBoxColumn.DataPropertyName = "Ожидаемая_доходность";
            this.ожидаемаядоходностьDataGridViewTextBoxColumn.HeaderText = "Ожидаемая_доходность";
            this.ожидаемаядоходностьDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.ожидаемаядоходностьDataGridViewTextBoxColumn.Name = "ожидаемаядоходностьDataGridViewTextBoxColumn";
            this.ожидаемаядоходностьDataGridViewTextBoxColumn.Width = 140;
            // 
            // iDклиентаDataGridViewTextBoxColumn
            // 
            this.iDклиентаDataGridViewTextBoxColumn.DataPropertyName = "ID_клиента";
            this.iDклиентаDataGridViewTextBoxColumn.DataSource = this.компанияклиент1BindingSource;
            this.iDклиентаDataGridViewTextBoxColumn.DisplayMember = "Название_компании";
            this.iDклиентаDataGridViewTextBoxColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.iDклиентаDataGridViewTextBoxColumn.HeaderText = "Компания клиент";
            this.iDклиентаDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iDклиентаDataGridViewTextBoxColumn.Name = "iDклиентаDataGridViewTextBoxColumn";
            this.iDклиентаDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.iDклиентаDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.iDклиентаDataGridViewTextBoxColumn.ValueMember = "ID_клиента";
            // 
            // iDценнойбумагиDataGridViewTextBoxColumn
            // 
            this.iDценнойбумагиDataGridViewTextBoxColumn.DataPropertyName = "ID_ценной_бумаги";
            this.iDценнойбумагиDataGridViewTextBoxColumn.DataSource = this.ценнаябумага2BindingSource;
            this.iDценнойбумагиDataGridViewTextBoxColumn.DisplayMember = "Название";
            this.iDценнойбумагиDataGridViewTextBoxColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.iDценнойбумагиDataGridViewTextBoxColumn.HeaderText = "Название";
            this.iDценнойбумагиDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iDценнойбумагиDataGridViewTextBoxColumn.Name = "iDценнойбумагиDataGridViewTextBoxColumn";
            this.iDценнойбумагиDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.iDценнойбумагиDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.iDценнойбумагиDataGridViewTextBoxColumn.ValueMember = "ID_ценной_бумаги";
            this.iDценнойбумагиDataGridViewTextBoxColumn.Width = 125;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 69);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(139, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Конец периода";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(190, 26);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 28);
            this.dateTimePicker1.TabIndex = 3;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(190, 65);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(200, 28);
            this.dateTimePicker2.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 65);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(176, 22);
            this.label4.TabIndex = 2;
            this.label4.Text = "Конечное значение";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(230, 26);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(123, 28);
            this.textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(230, 60);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(123, 28);
            this.textBox2.TabIndex = 4;
            // 
            // Filter2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1071, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Filter2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Фильтрация 2";
            this.Load += new System.EventHandler(this.Filter2_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.инвестированиеDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.инвестиция3BindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.компанияклиент1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ценнаябумага2BindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem списокЦенныхБумагToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem списокКомпанийКлиентовToolStripMenuItem;
        private ИнвестированиеDataSet инвестированиеDataSet;
        private System.Windows.Forms.BindingSource инвестиция3BindingSource;
        private ИнвестированиеDataSetTableAdapters.Инвестиция_3TableAdapter инвестиция_3TableAdapter;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource компанияклиент1BindingSource;
        private ИнвестированиеDataSetTableAdapters.Компания_клиент_1TableAdapter компания_клиент_1TableAdapter;
        private System.Windows.Forms.BindingSource ценнаябумага2BindingSource;
        private ИнвестированиеDataSetTableAdapters.Ценная_бумага_2TableAdapter ценная_бумага_2TableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn iDинвестицииDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn датаинвестированияDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ценаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn количествоценныхбумагDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ожидаемаядоходностьDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn iDклиентаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn iDценнойбумагиDataGridViewTextBoxColumn;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label4;
    }
}