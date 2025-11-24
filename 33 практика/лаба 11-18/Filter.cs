using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace лаба_11_18
{
    public partial class Filter : Form
    {
        public Filter()
        {
            InitializeComponent();
        }

        private void списокКомпанийКлиентовToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Filter2 f = new Filter2();
            f.ShowDialog();
        }

        private void Filter_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Инвестиционная_компания_5". При необходимости она может быть перемещена или удалена.
            this.инвестиционная_компания_5TableAdapter.Fill(this.инвестированиеDataSet.Инвестиционная_компания_5);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Тип_ценной_бумаги_4". При необходимости она может быть перемещена или удалена.
            this.тип_ценной_бумаги_4TableAdapter.Fill(this.инвестированиеDataSet.Тип_ценной_бумаги_4);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Ценная_бумага_2". При необходимости она может быть перемещена или удалена.
            this.ценная_бумага_2TableAdapter.Fill(this.инвестированиеDataSet.Ценная_бумага_2);

        }

        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ценнаябумага2BindingSource.Filter = string.Format
                   ("Название Like '{0}%'", textBox1.Text);
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
                ценнаябумага2BindingSource.Filter = string.Format("ID_типа ='{0}'", comboBox1.SelectedValue);
            else if (checkBox2.Checked == false)
                ценнаябумага2BindingSource.RemoveFilter();
        }
    }
}
