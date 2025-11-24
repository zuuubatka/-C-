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
    public partial class Form4 : Form
    {
        string filePath = "listItems.txt";
        public Form4()
        {
            InitializeComponent();
            
            LoadListItems();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                listBox1.Items.Add(textBox1.Text);
                textBox1.Clear();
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
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить выбранный элемент?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    listBox1.Items.Remove(listBox1.SelectedItem);
                    File.WriteAllLines(filePath, listBox1.Items.Cast<string>());
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите элемент для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
