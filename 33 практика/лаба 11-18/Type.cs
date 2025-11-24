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
    public partial class Type : Form
    {
        public Type()
        {
            InitializeComponent();
        }

        private void Type_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Инвестиционная_компания_5". При необходимости она может быть перемещена или удалена.
            this.инвестиционная_компания_5TableAdapter.Fill(this.инвестированиеDataSet.Инвестиционная_компания_5);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "инвестированиеDataSet.Тип_ценной_бумаги_4". При необходимости она может быть перемещена или удалена.
            this.тип_ценной_бумаги_4TableAdapter.Fill(this.инвестированиеDataSet.Тип_ценной_бумаги_4);

        }
    }
}
