namespace лаба_11_18
{
    partial class Cen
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Cen));
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.iDценнойбумагиDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.названиеDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.уровеньрискаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ценаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iDтипаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.типценнойбумаги4BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.инвестированиеDataSet = new лаба_11_18.ИнвестированиеDataSet();
            this.iDкомпанииDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.инвестиционнаякомпания5BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ценнаябумага2BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ценная_бумага_2TableAdapter = new лаба_11_18.ИнвестированиеDataSetTableAdapters.Ценная_бумага_2TableAdapter();
            this.panel1 = new System.Windows.Forms.Panel();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.yr = new System.Windows.Forms.ComboBox();
            this.Namek = new System.Windows.Forms.TextBox();
            this.тип_ценной_бумаги_4TableAdapter = new лаба_11_18.ИнвестированиеDataSetTableAdapters.Тип_ценной_бумаги_4TableAdapter();
            this.инвестиционная_компания_5TableAdapter = new лаба_11_18.ИнвестированиеDataSetTableAdapters.Инвестиционная_компания_5TableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.типценнойбумаги4BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.инвестированиеDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.инвестиционнаякомпания5BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ценнаябумага2BindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(3, 208);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(258, 20);
            this.label5.TabIndex = 5;
            this.label5.Text = "Инвестиционная компания";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(77, 162);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(184, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Тип ценной бумаги";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(205, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Цена";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(115, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(146, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Уровень риска";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(162, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Название";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.iDценнойбумагиDataGridViewTextBoxColumn,
            this.названиеDataGridViewTextBoxColumn,
            this.уровеньрискаDataGridViewTextBoxColumn,
            this.ценаDataGridViewTextBoxColumn,
            this.iDтипаDataGridViewTextBoxColumn,
            this.iDкомпанииDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.ценнаябумага2BindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(912, 219);
            this.dataGridView1.TabIndex = 0;
            // 
            // iDценнойбумагиDataGridViewTextBoxColumn
            // 
            this.iDценнойбумагиDataGridViewTextBoxColumn.DataPropertyName = "ID_ценной_бумаги";
            this.iDценнойбумагиDataGridViewTextBoxColumn.HeaderText = "ID_ценной_бумаги";
            this.iDценнойбумагиDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iDценнойбумагиDataGridViewTextBoxColumn.Name = "iDценнойбумагиDataGridViewTextBoxColumn";
            this.iDценнойбумагиDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDценнойбумагиDataGridViewTextBoxColumn.Visible = false;
            this.iDценнойбумагиDataGridViewTextBoxColumn.Width = 125;
            // 
            // названиеDataGridViewTextBoxColumn
            // 
            this.названиеDataGridViewTextBoxColumn.DataPropertyName = "Название";
            this.названиеDataGridViewTextBoxColumn.HeaderText = "Название";
            this.названиеDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.названиеDataGridViewTextBoxColumn.Name = "названиеDataGridViewTextBoxColumn";
            this.названиеDataGridViewTextBoxColumn.ReadOnly = true;
            this.названиеDataGridViewTextBoxColumn.Width = 140;
            // 
            // уровеньрискаDataGridViewTextBoxColumn
            // 
            this.уровеньрискаDataGridViewTextBoxColumn.DataPropertyName = "Уровень_риска";
            this.уровеньрискаDataGridViewTextBoxColumn.HeaderText = "Уровень_риска";
            this.уровеньрискаDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.уровеньрискаDataGridViewTextBoxColumn.Name = "уровеньрискаDataGridViewTextBoxColumn";
            this.уровеньрискаDataGridViewTextBoxColumn.ReadOnly = true;
            this.уровеньрискаDataGridViewTextBoxColumn.Width = 120;
            // 
            // ценаDataGridViewTextBoxColumn
            // 
            this.ценаDataGridViewTextBoxColumn.DataPropertyName = "Цена";
            dataGridViewCellStyle1.Format = "C2";
            dataGridViewCellStyle1.NullValue = null;
            this.ценаDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle1;
            this.ценаDataGridViewTextBoxColumn.HeaderText = "Цена";
            this.ценаDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.ценаDataGridViewTextBoxColumn.Name = "ценаDataGridViewTextBoxColumn";
            this.ценаDataGridViewTextBoxColumn.ReadOnly = true;
            this.ценаDataGridViewTextBoxColumn.Width = 125;
            // 
            // iDтипаDataGridViewTextBoxColumn
            // 
            this.iDтипаDataGridViewTextBoxColumn.DataPropertyName = "ID_типа";
            this.iDтипаDataGridViewTextBoxColumn.DataSource = this.типценнойбумаги4BindingSource;
            this.iDтипаDataGridViewTextBoxColumn.DisplayMember = "Тип";
            this.iDтипаDataGridViewTextBoxColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.iDтипаDataGridViewTextBoxColumn.HeaderText = "Тип ценной бумаги";
            this.iDтипаDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iDтипаDataGridViewTextBoxColumn.Name = "iDтипаDataGridViewTextBoxColumn";
            this.iDтипаDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDтипаDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.iDтипаDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.iDтипаDataGridViewTextBoxColumn.ValueMember = "ID_типа";
            this.iDтипаDataGridViewTextBoxColumn.Width = 140;
            // 
            // типценнойбумаги4BindingSource
            // 
            this.типценнойбумаги4BindingSource.DataMember = "Тип_ценной_бумаги_4";
            this.типценнойбумаги4BindingSource.DataSource = this.инвестированиеDataSet;
            // 
            // инвестированиеDataSet
            // 
            this.инвестированиеDataSet.DataSetName = "ИнвестированиеDataSet";
            this.инвестированиеDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // iDкомпанииDataGridViewTextBoxColumn
            // 
            this.iDкомпанииDataGridViewTextBoxColumn.DataPropertyName = "ID_компании";
            this.iDкомпанииDataGridViewTextBoxColumn.DataSource = this.инвестиционнаякомпания5BindingSource;
            this.iDкомпанииDataGridViewTextBoxColumn.DisplayMember = "Название";
            this.iDкомпанииDataGridViewTextBoxColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.iDкомпанииDataGridViewTextBoxColumn.HeaderText = "Инвестиционная компания";
            this.iDкомпанииDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iDкомпанииDataGridViewTextBoxColumn.Name = "iDкомпанииDataGridViewTextBoxColumn";
            this.iDкомпанииDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDкомпанииDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.iDкомпанииDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.iDкомпанииDataGridViewTextBoxColumn.ValueMember = "ID_компании";
            this.iDкомпанииDataGridViewTextBoxColumn.Width = 110;
            // 
            // инвестиционнаякомпания5BindingSource
            // 
            this.инвестиционнаякомпания5BindingSource.DataMember = "Инвестиционная_компания_5";
            this.инвестиционнаякомпания5BindingSource.DataSource = this.инвестированиеDataSet;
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
            // panel1
            // 
            this.panel1.Controls.Add(this.comboBox2);
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.button5);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.yr);
            this.panel1.Controls.Add(this.Namek);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 219);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(912, 282);
            this.panel1.TabIndex = 6;
            // 
            // comboBox2
            // 
            this.comboBox2.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.ценнаябумага2BindingSource, "ID_компании", true));
            this.comboBox2.DataSource = this.инвестиционнаякомпания5BindingSource;
            this.comboBox2.DisplayMember = "Название";
            this.comboBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(291, 203);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(197, 30);
            this.comboBox2.TabIndex = 20;
            this.comboBox2.ValueMember = "ID_компании";
            // 
            // comboBox1
            // 
            this.comboBox1.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.ценнаябумага2BindingSource, "ID_типа", true));
            this.comboBox1.DataSource = this.типценнойбумаги4BindingSource;
            this.comboBox1.DisplayMember = "Тип";
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(291, 157);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(197, 30);
            this.comboBox1.TabIndex = 19;
            this.comboBox1.ValueMember = "ID_типа";
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button5.Location = new System.Drawing.Point(582, 187);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(144, 39);
            this.button5.TabIndex = 18;
            this.button5.Text = "Отменить";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click_1);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button4.Location = new System.Drawing.Point(743, 187);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(141, 39);
            this.button4.TabIndex = 17;
            this.button4.Text = "Применить";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button3.Location = new System.Drawing.Point(743, 131);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(141, 39);
            this.button3.TabIndex = 16;
            this.button3.Text = "Удалить";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Location = new System.Drawing.Point(743, 76);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(141, 39);
            this.button2.TabIndex = 15;
            this.button2.Text = "Изменить";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(743, 22);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(141, 39);
            this.button1.TabIndex = 14;
            this.button1.Text = "Добавить";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ценнаябумага2BindingSource, "Цена", true));
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox1.Location = new System.Drawing.Point(291, 110);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(197, 27);
            this.textBox1.TabIndex = 11;
            // 
            // yr
            // 
            this.yr.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ценнаябумага2BindingSource, "Уровень_риска", true));
            this.yr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.yr.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.yr.FormattingEnabled = true;
            this.yr.Items.AddRange(new object[] {
            "Низкий",
            "Средний",
            "Высокий"});
            this.yr.Location = new System.Drawing.Point(291, 62);
            this.yr.Name = "yr";
            this.yr.Size = new System.Drawing.Size(197, 28);
            this.yr.TabIndex = 10;
            // 
            // Namek
            // 
            this.Namek.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.ценнаябумага2BindingSource, "Название", true));
            this.Namek.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Namek.Location = new System.Drawing.Point(291, 16);
            this.Namek.Name = "Namek";
            this.Namek.Size = new System.Drawing.Size(197, 27);
            this.Namek.TabIndex = 9;
            // 
            // тип_ценной_бумаги_4TableAdapter
            // 
            this.тип_ценной_бумаги_4TableAdapter.ClearBeforeFill = true;
            // 
            // инвестиционная_компания_5TableAdapter
            // 
            this.инвестиционная_компания_5TableAdapter.ClearBeforeFill = true;
            // 
            // Cen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(912, 501);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Cen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ценные бумаги";
            this.Load += new System.EventHandler(this.Cen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.типценнойбумаги4BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.инвестированиеDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.инвестиционнаякомпания5BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ценнаябумага2BindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView1;
        private ИнвестированиеDataSet инвестированиеDataSet;
        private System.Windows.Forms.BindingSource ценнаябумага2BindingSource;
        private ИнвестированиеDataSetTableAdapters.Ценная_бумага_2TableAdapter ценная_бумага_2TableAdapter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox Namek;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox yr;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.BindingSource типценнойбумаги4BindingSource;
        private ИнвестированиеDataSetTableAdapters.Тип_ценной_бумаги_4TableAdapter тип_ценной_бумаги_4TableAdapter;
        private System.Windows.Forms.BindingSource инвестиционнаякомпания5BindingSource;
        private ИнвестированиеDataSetTableAdapters.Инвестиционная_компания_5TableAdapter инвестиционная_компания_5TableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn iDценнойбумагиDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn названиеDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn уровеньрискаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ценаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn iDтипаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn iDкомпанииDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}