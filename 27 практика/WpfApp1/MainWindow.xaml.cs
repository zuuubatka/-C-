using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        string filePath = "listItems.txt";
        string filePathbin = "listbin.txt";

        public MainWindow()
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

        private void Button3_Click(object sender, RoutedEventArgs e)
        {
            var form = new SecondWindow();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }

        private void Button4_Click(object sender, RoutedEventArgs e)
        {
            using (var stream = new FileStream(filePathbin, FileMode.Create))
            {
                var formatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
                var items = listBox1.Items.Cast<string>().ToList();
                formatter.Serialize(stream, items);
            }
        }

        private void CheckBox1_CheckedChanged(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                var item = listBox1.Items[i].ToString();
                listBox1.Items[i] = item.ToUpper();
            }
            File.WriteAllLines(filePath, listBox1.Items.Cast<string>());
        }
    }
}