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
    public partial class Filter2 : Form
    {
        public Filter2()
        {
            InitializeComponent();
        }

        private void списокЦенныхБумагToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Filter f = new Filter();
            f.ShowDialog();
        }

        private void Filter2_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Ценная_бумага_2". При необходимости она может быть перемещена или удалена.
            this.ценная_бумага_2TableAdapter.Fill(this.инвестированиеDataSet.Ценная_бумага_2);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Компания_клиент_1". При необходимости она может быть перемещена или удалена.
            this.компания_клиент_1TableAdapter.Fill(this.инвестированиеDataSet.Компания_клиент_1);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Инвестиция_3". При необходимости она может быть перемещена или удалена.
            this.инвестиция_3TableAdapter.Fill(this.инвестированиеDataSet.Инвестиция_3);

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
                инвестиция3BindingSource.Filter =
                string.Format("Дата_инвестирования >= #{0:yyyy/MM/dd}# And Дата_инвестирования <= #{1:yyyy/MM/dd}#", dateTimePicker1.Value,
                                            dateTimePicker2.Value);
            else if (checkBox1.Checked == false)
                инвестиция3BindingSource.RemoveFilter();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
                инвестиция3BindingSource.Filter = string.Format("Цена >= {0} And Цена <= {1}", textBox1.Text, textBox2.Text);
            else if (checkBox2.Checked == false)
                инвестиция3BindingSource.RemoveFilter();

        }
    }
}
