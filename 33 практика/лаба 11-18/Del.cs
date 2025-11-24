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
    public partial class Del : Form
    {
        public Del()
        {
            InitializeComponent();
        }

        static public bool DeleteBool = false;

        private void button1_Click(object sender, EventArgs e)
        {
            DeleteBool = true;
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DeleteBool = false;
            Close();
        }
    }
}
