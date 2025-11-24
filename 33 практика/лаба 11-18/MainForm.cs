using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace лаба_11_18
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Ценная_бумага_2". При необходимости она может быть перемещена или удалена.
            this.ценная_бумага_2TableAdapter.Fill(this.инвестированиеDataSet.Ценная_бумага_2);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Инвестиция_3". При необходимости она может быть перемещена или удалена.
            this.инвестиция_3TableAdapter.Fill(this.инвестированиеDataSet.Инвестиция_3);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Компания_клиент_1". При необходимости она может быть перемещена или удалена.
            this.компания_клиент_1TableAdapter.Fill(this.инвестированиеDataSet.Компания_клиент_1);

        }

        private void редактированиеИныToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditForm WWD = new EditForm();
            WWD.ShowDialog();
        }

        private void ценныеБумагиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cen WWD = new Cen();
            WWD.ShowDialog();
        }

        private void другаяИнформацияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Type WWD = new Type();
            WWD.ShowDialog();
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            {
                summa();
            }
        }
        private void summa()
        {
            for (int i = 0; i < dataGridView2.Rows.Count - 1; i++)
            {
                double ab = Convert.ToDouble(dataGridView2.Rows[i].Cells[2].Value);
                double sm = Convert.ToDouble(dataGridView2.Rows[i].Cells[3].Value);
                //double kl = Convert.ToDouble(dataGridView3.Rows[i].Cells[4].Value);
                double summa = 0;
                summa = ab*sm;
                dataGridView2.Rows[i].Cells[7].Value = summa;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            summa();
        }

        private void фильтрацияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Filter f = new Filter();
            f.ShowDialog();
        }
    }
}
