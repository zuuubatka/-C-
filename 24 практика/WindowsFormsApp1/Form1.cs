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

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        string filePath = "listItems.txt";
        public Form1()
        {
            InitializeComponent();
            LoadListItems();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text!="")
            {
                listBox1.Items.Add(textBox1.Text);
                textBox1.Clear();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (button2.Text == "Удалить")
            {
                var selectedItems = listBox1.SelectedItems.Cast<string>().ToList();
                foreach (var item in selectedItems)
                {
                    listBox1.Items.Remove(item);
                }
            }
            else if (button2.Text == "Отменить")
            {
                textBox1.Clear();
                button3.Text = "Изменить";
                button2.Text = "Удалить";
            }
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

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            File.WriteAllLines(filePath, listBox1.Items.Cast<string>());
            base.OnFormClosing(e);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (button3.Text == "Изменить")
            {
                if (listBox1.SelectedItem != null)
                {
                    int index = listBox1.SelectedIndex;
                    var its = listBox1.Items[index];
                    textBox1.Text = its.ToString();
                    button3.Text = "Сохранить";
                    button2.Text = "Отменить";
                    button3.Tag = index;
                }
            }
            else if (button3.Text == "Сохранить" && button3.Tag is int savedIndex)
            {
                if (savedIndex >= 0 && savedIndex < listBox1.Items.Count)
                {
                    listBox1.Items[savedIndex] = textBox1.Text;
                    File.WriteAllLines(filePath, listBox1.Items.Cast<string>());
                    textBox1.Clear();
                    button3.Text = "Изменить";
                    button2.Text = "Удалить";
                }
            }
        }
    }
}
