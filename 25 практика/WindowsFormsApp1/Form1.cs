using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Runtime.Serialization.Formatters.Binary;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        string filePath = "listItems.txt";
        string filePathbin = "listbin.txt";
        public Form1()
        {
            InitializeComponent();
            LoadListItems();
        }
        private void LoadListItems()
        {
            if (File.Exists(filePath))
            {
                var items = File.ReadAllLines(filePath);
                foreach (var item in items)
                {
                    listBox1.Items.Add(item);
                }
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Form3 form = new Form3();
            this.Hide();
            form.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            using (var stream = new FileStream(filePathbin, FileMode.Create))
            {
                var formatter = new BinaryFormatter();
                var items = new List<string>();

                foreach (var item in listBox1.Items)
                {
                    items.Add(item.ToString()); 
                }

                formatter.Serialize(stream, items); 
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            /* for (int i = 0; i < listBox1.Items.Count; i++)
             {
                 using (var stream = new FileStream(filePath, FileMode.Create))
                 {
                     var formatter = new BinaryFormatter();
                     var items = new List<string>();

                     foreach (var ite in listBox1.Items)
                     {
                         string iteo = listBox1.Items[i].ToString();
                         listBox1.Items[i] = iteo.ToUpper();
                         items.Add(iteo.ToString());
                     }

                     formatter.Serialize(stream, items);
                 }
             }*/
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                var item = listBox1.Items[i].ToString();
                listBox1.Items[i] = item.ToUpper();
            }
            
            File.WriteAllLines(filePath, listBox1.Items.Cast<string>());
           // listBox1 = null;
            // base.OnFormClosing(e);
            LoadListItems();
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                var item = listBox1.Items[i].ToString();
                listBox1.Items[i] = item.ToLower();
            }
            File.WriteAllLines(filePath, listBox1.Items.Cast<string>());

        }
    }
}
