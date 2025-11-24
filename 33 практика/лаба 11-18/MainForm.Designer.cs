using System.Drawing;

namespace лаба_11_18
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.iDклиентаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.названиекомпанииDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.типсобственностиDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.адресDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.номертелефонаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.фамилияDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.имяDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.отчествоDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.компанияклиент1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.инвестированиеDataSet = new лаба_11_18.ИнвестированиеDataSet();
            this.компания_клиент_1TableAdapter = new лаба_11_18.ИнвестированиеDataSetTableAdapters.Компания_клиент_1TableAdapter();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.iDинвестицииDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.датаинвестированияDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ценаDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.количествоценныхбумагDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ожидаемаядоходностьDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iDклиентаDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iDценнойбумагиDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ценнаябумага2BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.Сумма_в_месяц = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fKИнвестициIDкл440B1D61BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.инвестиция_3TableAdapter = new лаба_11_18.ИнвестированиеDataSetTableAdapters.Инвестиция_3TableAdapter();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.редактированиеИныToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ценныеБумагиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.другаяИнформацияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.ценная_бумага_2TableAdapter = new лаба_11_18.ИнвестированиеDataSetTableAdapters.Ценная_бумага_2TableAdapter();
            this.фильтрацияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.компанияклиент1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.инвестированиеDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ценнаябумага2BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKИнвестициIDкл440B1D61BindingSource)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.iDклиентаDataGridViewTextBoxColumn,
            this.названиекомпанииDataGridViewTextBoxColumn,
            this.типсобственностиDataGridViewTextBoxColumn,
            this.адресDataGridViewTextBoxColumn,
            this.номертелефонаDataGridViewTextBoxColumn,
            this.фамилияDataGridViewTextBoxColumn,
            this.имяDataGridViewTextBoxColumn,
            this.отчествоDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.компанияклиент1BindingSource;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.YellowGreen;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.YellowGreen;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1234, 314);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // iDклиентаDataGridViewTextBoxColumn
            // 
            this.iDклиентаDataGridViewTextBoxColumn.DataPropertyName = "ID_клиента";
            this.iDклиентаDataGridViewTextBoxColumn.HeaderText = "ID_клиента";
            this.iDклиентаDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iDклиентаDataGridViewTextBoxColumn.Name = "iDклиентаDataGridViewTextBoxColumn";
            this.iDклиентаDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDклиентаDataGridViewTextBoxColumn.Visible = false;
            this.iDклиентаDataGridViewTextBoxColumn.Width = 80;
            // 
            // названиекомпанииDataGridViewTextBoxColumn
            // 
            this.названиекомпанииDataGridViewTextBoxColumn.DataPropertyName = "Название_компании";
            this.названиекомпанииDataGridViewTextBoxColumn.HeaderText = "Название_компании";
            this.названиекомпанииDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.названиекомпанииDataGridViewTextBoxColumn.Name = "названиекомпанииDataGridViewTextBoxColumn";
            this.названиекомпанииDataGridViewTextBoxColumn.ReadOnly = true;
            this.названиекомпанииDataGridViewTextBoxColumn.Width = 130;
            // 
            // типсобственностиDataGridViewTextBoxColumn
            // 
            this.типсобственностиDataGridViewTextBoxColumn.DataPropertyName = "Тип_собственности";
            this.типсобственностиDataGridViewTextBoxColumn.HeaderText = "Тип_собственности";
            this.типсобственностиDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.типсобственностиDataGridViewTextBoxColumn.Name = "типсобственностиDataGridViewTextBoxColumn";
            this.типсобственностиDataGridViewTextBoxColumn.ReadOnly = true;
            this.типсобственностиDataGridViewTextBoxColumn.Width = 125;
            // 
            // адресDataGridViewTextBoxColumn
            // 
            this.адресDataGridViewTextBoxColumn.DataPropertyName = "Адрес";
            this.адресDataGridViewTextBoxColumn.HeaderText = "Адрес";
            this.адресDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.адресDataGridViewTextBoxColumn.Name = "адресDataGridViewTextBoxColumn";
            this.адресDataGridViewTextBoxColumn.ReadOnly = true;
            this.адресDataGridViewTextBoxColumn.Width = 125;
            // 
            // номертелефонаDataGridViewTextBoxColumn
            // 
            this.номертелефонаDataGridViewTextBoxColumn.DataPropertyName = "Номер_телефона";
            dataGridViewCellStyle2.NullValue = "+37529";
            this.номертелефонаDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            this.номертелефонаDataGridViewTextBoxColumn.HeaderText = "Номер_телефона";
            this.номертелефонаDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.номертелефонаDataGridViewTextBoxColumn.Name = "номертелефонаDataGridViewTextBoxColumn";
            this.номертелефонаDataGridViewTextBoxColumn.ReadOnly = true;
            this.номертелефонаDataGridViewTextBoxColumn.Width = 125;
            // 
            // фамилияDataGridViewTextBoxColumn
            // 
            this.фамилияDataGridViewTextBoxColumn.DataPropertyName = "Фамилия";
            this.фамилияDataGridViewTextBoxColumn.HeaderText = "Фамилия";
            this.фамилияDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.фамилияDataGridViewTextBoxColumn.Name = "фамилияDataGridViewTextBoxColumn";
            this.фамилияDataGridViewTextBoxColumn.ReadOnly = true;
            this.фамилияDataGridViewTextBoxColumn.Width = 115;
            // 
            // имяDataGridViewTextBoxColumn
            // 
            this.имяDataGridViewTextBoxColumn.DataPropertyName = "Имя";
            this.имяDataGridViewTextBoxColumn.HeaderText = "Имя";
            this.имяDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.имяDataGridViewTextBoxColumn.Name = "имяDataGridViewTextBoxColumn";
            this.имяDataGridViewTextBoxColumn.ReadOnly = true;
            this.имяDataGridViewTextBoxColumn.Width = 115;
            // 
            // отчествоDataGridViewTextBoxColumn
            // 
            this.отчествоDataGridViewTextBoxColumn.DataPropertyName = "Отчество";
            this.отчествоDataGridViewTextBoxColumn.HeaderText = "Отчество";
            this.отчествоDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.отчествоDataGridViewTextBoxColumn.Name = "отчествоDataGridViewTextBoxColumn";
            this.отчествоDataGridViewTextBoxColumn.ReadOnly = true;
            this.отчествоDataGridViewTextBoxColumn.Width = 115;
            // 
            // компанияклиент1BindingSource
            // 
            this.компанияклиент1BindingSource.DataMember = "Компания_клиент_1";
            this.компанияклиент1BindingSource.DataSource = this.инвестированиеDataSet;
            // 
            // инвестированиеDataSet
            // 
            this.инвестированиеDataSet.DataSetName = "ИнвестированиеDataSet";
            this.инвестированиеDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // компания_клиент_1TableAdapter
            // 
            this.компания_клиент_1TableAdapter.ClearBeforeFill = true;
            // 
            // dataGridView2
            // 
            this.dataGridView2.AutoGenerateColumns = false;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.LightGreen;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.iDинвестицииDataGridViewTextBoxColumn,
            this.датаинвестированияDataGridViewTextBoxColumn,
            this.ценаDataGridViewTextBoxColumn,
            this.количествоценныхбумагDataGridViewTextBoxColumn,
            this.ожидаемаядоходностьDataGridViewTextBoxColumn,
            this.iDклиентаDataGridViewTextBoxColumn1,
            this.iDценнойбумагиDataGridViewTextBoxColumn,
            this.Сумма_в_месяц});
            this.dataGridView2.DataSource = this.fKИнвестициIDкл440B1D61BindingSource;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.YellowGreen;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView2.DefaultCellStyle = dataGridViewCellStyle9;
            this.dataGridView2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView2.EnableHeadersVisualStyles = false;
            this.dataGridView2.Location = new System.Drawing.Point(0, 0);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.YellowGreen;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView2.RowHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView2.Size = new System.Drawing.Size(1234, 208);
            this.dataGridView2.TabIndex = 1;
            // 
            // iDинвестицииDataGridViewTextBoxColumn
            // 
            this.iDинвестицииDataGridViewTextBoxColumn.DataPropertyName = "ID_инвестиции";
            this.iDинвестицииDataGridViewTextBoxColumn.HeaderText = "ID_инвестиции";
            this.iDинвестицииDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iDинвестицииDataGridViewTextBoxColumn.Name = "iDинвестицииDataGridViewTextBoxColumn";
            this.iDинвестицииDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDинвестицииDataGridViewTextBoxColumn.Visible = false;
            this.iDинвестицииDataGridViewTextBoxColumn.Width = 125;
            // 
            // датаинвестированияDataGridViewTextBoxColumn
            // 
            this.датаинвестированияDataGridViewTextBoxColumn.DataPropertyName = "Дата_инвестирования";
            dataGridViewCellStyle6.Format = "D";
            dataGridViewCellStyle6.NullValue = null;
            this.датаинвестированияDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle6;
            this.датаинвестированияDataGridViewTextBoxColumn.HeaderText = "Дата_инвестирования";
            this.датаинвестированияDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.датаинвестированияDataGridViewTextBoxColumn.Name = "датаинвестированияDataGridViewTextBoxColumn";
            this.датаинвестированияDataGridViewTextBoxColumn.ReadOnly = true;
            this.датаинвестированияDataGridViewTextBoxColumn.Width = 125;
            // 
            // ценаDataGridViewTextBoxColumn
            // 
            this.ценаDataGridViewTextBoxColumn.DataPropertyName = "Цена";
            dataGridViewCellStyle7.Format = "C2";
            dataGridViewCellStyle7.NullValue = null;
            this.ценаDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle7;
            this.ценаDataGridViewTextBoxColumn.HeaderText = "Цена";
            this.ценаDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.ценаDataGridViewTextBoxColumn.Name = "ценаDataGridViewTextBoxColumn";
            this.ценаDataGridViewTextBoxColumn.ReadOnly = true;
            this.ценаDataGridViewTextBoxColumn.Width = 80;
            // 
            // количествоценныхбумагDataGridViewTextBoxColumn
            // 
            this.количествоценныхбумагDataGridViewTextBoxColumn.DataPropertyName = "Количество_ценных_бумаг";
            this.количествоценныхбумагDataGridViewTextBoxColumn.HeaderText = "Количество_ценных_бумаг";
            this.количествоценныхбумагDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.количествоценныхбумагDataGridViewTextBoxColumn.Name = "количествоценныхбумагDataGridViewTextBoxColumn";
            this.количествоценныхбумагDataGridViewTextBoxColumn.ReadOnly = true;
            this.количествоценныхбумагDataGridViewTextBoxColumn.Width = 160;
            // 
            // ожидаемаядоходностьDataGridViewTextBoxColumn
            // 
            this.ожидаемаядоходностьDataGridViewTextBoxColumn.DataPropertyName = "Ожидаемая_доходность";
            dataGridViewCellStyle8.Format = "C2";
            dataGridViewCellStyle8.NullValue = null;
            this.ожидаемаядоходностьDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle8;
            this.ожидаемаядоходностьDataGridViewTextBoxColumn.HeaderText = "Ожидаемая_доходность";
            this.ожидаемаядоходностьDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.ожидаемаядоходностьDataGridViewTextBoxColumn.Name = "ожидаемаядоходностьDataGridViewTextBoxColumn";
            this.ожидаемаядоходностьDataGridViewTextBoxColumn.ReadOnly = true;
            this.ожидаемаядоходностьDataGridViewTextBoxColumn.Width = 135;
            // 
            // iDклиентаDataGridViewTextBoxColumn1
            // 
            this.iDклиентаDataGridViewTextBoxColumn1.DataPropertyName = "ID_клиента";
            this.iDклиентаDataGridViewTextBoxColumn1.HeaderText = "ID_клиента";
            this.iDклиентаDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.iDклиентаDataGridViewTextBoxColumn1.Name = "iDклиентаDataGridViewTextBoxColumn1";
            this.iDклиентаDataGridViewTextBoxColumn1.ReadOnly = true;
            this.iDклиентаDataGridViewTextBoxColumn1.Visible = false;
            this.iDклиентаDataGridViewTextBoxColumn1.Width = 70;
            // 
            // iDценнойбумагиDataGridViewTextBoxColumn
            // 
            this.iDценнойбумагиDataGridViewTextBoxColumn.DataPropertyName = "ID_ценной_бумаги";
            this.iDценнойбумагиDataGridViewTextBoxColumn.DataSource = this.ценнаябумага2BindingSource;
            this.iDценнойбумагиDataGridViewTextBoxColumn.DisplayMember = "Название";
            this.iDценнойбумагиDataGridViewTextBoxColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.iDценнойбумагиDataGridViewTextBoxColumn.HeaderText = "Название ценной бумаги";
            this.iDценнойбумагиDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iDценнойбумагиDataGridViewTextBoxColumn.Name = "iDценнойбумагиDataGridViewTextBoxColumn";
            this.iDценнойбумагиDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDценнойбумагиDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.iDценнойбумагиDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.iDценнойбумагиDataGridViewTextBoxColumn.ValueMember = "ID_ценной_бумаги";
            this.iDценнойбумагиDataGridViewTextBoxColumn.Width = 170;
            // 
            // ценнаябумага2BindingSource
            // 
            this.ценнаябумага2BindingSource.DataMember = "Ценная_бумага_2";
            this.ценнаябумага2BindingSource.DataSource = this.инвестированиеDataSet;
            // 
            // Сумма_в_месяц
            // 
            this.Сумма_в_месяц.HeaderText = "Сумма в месяц";
            this.Сумма_в_месяц.MinimumWidth = 6;
            this.Сумма_в_месяц.Name = "Сумма_в_месяц";
            this.Сумма_в_месяц.ReadOnly = true;
            this.Сумма_в_месяц.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Сумма_в_месяц.Width = 125;
            // 
            // fKИнвестициIDкл440B1D61BindingSource
            // 
            this.fKИнвестициIDкл440B1D61BindingSource.DataMember = "FK__Инвестици__ID_кл__440B1D61";
            this.fKИнвестициIDкл440B1D61BindingSource.DataSource = this.компанияклиент1BindingSource;
            // 
            // инвестиция_3TableAdapter
            // 
            this.инвестиция_3TableAdapter.ClearBeforeFill = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.редактированиеИныToolStripMenuItem,
            this.ценныеБумагиToolStripMenuItem,
            this.другаяИнформацияToolStripMenuItem,
            this.фильтрацияToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1234, 28);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // редактированиеИныToolStripMenuItem
            // 
            this.редактированиеИныToolStripMenuItem.Name = "редактированиеИныToolStripMenuItem";
            this.редактированиеИныToolStripMenuItem.Size = new System.Drawing.Size(193, 24);
            this.редактированиеИныToolStripMenuItem.Text = "Редактирование данных";
            this.редактированиеИныToolStripMenuItem.Click += new System.EventHandler(this.редактированиеИныToolStripMenuItem_Click);
            // 
            // ценныеБумагиToolStripMenuItem
            // 
            this.ценныеБумагиToolStripMenuItem.Name = "ценныеБумагиToolStripMenuItem";
            this.ценныеБумагиToolStripMenuItem.Size = new System.Drawing.Size(133, 24);
            this.ценныеБумагиToolStripMenuItem.Text = "Ценные бумаги";
            this.ценныеБумагиToolStripMenuItem.Click += new System.EventHandler(this.ценныеБумагиToolStripMenuItem_Click);
            // 
            // другаяИнформацияToolStripMenuItem
            // 
            this.другаяИнформацияToolStripMenuItem.Name = "другаяИнформацияToolStripMenuItem";
            this.другаяИнформацияToolStripMenuItem.Size = new System.Drawing.Size(166, 24);
            this.другаяИнформацияToolStripMenuItem.Text = "Другая информация";
            this.другаяИнформацияToolStripMenuItem.Click += new System.EventHandler(this.другаяИнформацияToolStripMenuItem_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(0, 27);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dataGridView1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dataGridView2);
            this.splitContainer1.Size = new System.Drawing.Size(1234, 526);
            this.splitContainer1.SplitterDistance = 314;
            this.splitContainer1.TabIndex = 3;
            // 
            // ценная_бумага_2TableAdapter
            // 
            this.ценная_бумага_2TableAdapter.ClearBeforeFill = true;
            // 
            // фильтрацияToolStripMenuItem
            // 
            this.фильтрацияToolStripMenuItem.Name = "фильтрацияToolStripMenuItem";
            this.фильтрацияToolStripMenuItem.Size = new System.Drawing.Size(108, 24);
            this.фильтрацияToolStripMenuItem.Text = "Фильтрация";
            this.фильтрацияToolStripMenuItem.Click += new System.EventHandler(this.фильтрацияToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1234, 553);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.splitContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Компании и инвестиции";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.компанияклиент1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.инвестированиеDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ценнаябумага2BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKИнвестициIDкл440B1D61BindingSource)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private ИнвестированиеDataSet инвестированиеDataSet;
        private System.Windows.Forms.BindingSource компанияклиент1BindingSource;
        private ИнвестированиеDataSetTableAdapters.Компания_клиент_1TableAdapter компания_клиент_1TableAdapter;
        private System.Windows.Forms.DataGridView dataGridView2;
        private ИнвестированиеDataSetTableAdapters.Инвестиция_3TableAdapter инвестиция_3TableAdapter;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ToolStripMenuItem редактированиеИныToolStripMenuItem;
        private System.Windows.Forms.BindingSource fKИнвестициIDкл440B1D61BindingSource;
        private System.Windows.Forms.ToolStripMenuItem ценныеБумагиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem другаяИнформацияToolStripMenuItem;
        private System.Windows.Forms.BindingSource ценнаябумага2BindingSource;
        private ИнвестированиеDataSetTableAdapters.Ценная_бумага_2TableAdapter ценная_бумага_2TableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn iDинвестицииDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn датаинвестированияDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ценаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn количествоценныхбумагDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ожидаемаядоходностьDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iDклиентаDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewComboBoxColumn iDценнойбумагиDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn Сумма_в_месяц;
        private System.Windows.Forms.DataGridViewTextBoxColumn iDклиентаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn названиекомпанииDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn типсобственностиDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn адресDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn номертелефонаDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn фамилияDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn имяDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn отчествоDataGridViewTextBoxColumn;
        private System.Windows.Forms.ToolStripMenuItem фильтрацияToolStripMenuItem;
    }
}

